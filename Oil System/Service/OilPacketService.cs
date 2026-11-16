using AutoMapper;
using FluentValidation;
using Oil_System.BaseInterface;
using Oil_System.Contract.BaseResponse;
using Oil_System.Contract.Pagination;
using Oil_System.Models;
using Oil_System.Resource.OilPacketDtos;
using SkiaSharp;

namespace Oil_System.Service
{
    #region Interfaces
    public interface IOilPacketService
    {
        Task<BaseResponse<PagedResult<OilPacketDto>>> GetAllOilPacketsAsync(SearchOilPacketsRequest search);
        Task<BaseResponse<OilPacketDto>> GetOilPacketByIdAsync(Guid id);
        Task<BaseResponse<bool>> CreateOilPacketAsync(CreateOilPacketsRequest oilPacket);
        Task<BaseResponse<bool>> UpdateOilPacketAsync(UpdateOilPacketsRequest oilPacket);
        Task<BaseResponse<bool>> DeleteOilPacketAsync(Guid id);

    }
    #endregion

    #region Implementations
    public class OilPacketService : ResponseHandler, IOilPacketService
    {
        #region Constants
        private const string ImagesFolder = "OilPackets-IMG";
        private const int ThumbnailSize = 300;
        private const int ThumbnailQuality = 80;
        #endregion

        #region Fields
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _environment;
        private readonly IValidator<CreateOilPacketsRequest> _createOilPacketValidator;
        private readonly IValidator<UpdateOilPacketsRequest> _updateOilPacketValidator;
        #endregion

        #region Constructor
        public OilPacketService(IUnitOfWork unitOfWork, IMapper mapper, IWebHostEnvironment environment, IValidator<CreateOilPacketsRequest> createOilPacketValidator, IValidator<UpdateOilPacketsRequest> updateOilPacketValidator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _environment = environment;
            _createOilPacketValidator = createOilPacketValidator;
            _updateOilPacketValidator = updateOilPacketValidator;
        }

        #endregion

        #region Methods

        public async Task<BaseResponse<PagedResult<OilPacketDto>>> GetAllOilPacketsAsync(SearchOilPacketsRequest search)
        {
            search.AddOilPacketFilter();
            var oilPackets = await _unitOfWork.oilPacketsRepository.GetAllAsync(search);

            if (oilPackets == null || !oilPackets.Items.Any())
            {
                return BadRequest<PagedResult<OilPacketDto>>("No oil packets found.");
            }

            var oilPacketDtos = _mapper.Map<PagedResult<OilPacketDto>>(oilPackets);
            foreach (var (oilPacket, oilPacketDto) in oilPackets.Items.Zip(oilPacketDtos.Items))
            {
                if (oilPacket == null || oilPacketDto == null)
                {
                    continue;
                }

                oilPacketDto.ThumbnailBase64 = await ReadImageBase64Async(oilPacket.ThumbnailFileName);
            }

            return Success<PagedResult<OilPacketDto>>(oilPacketDtos);
        }

        public async Task<BaseResponse<OilPacketDto>> GetOilPacketByIdAsync(Guid id)
        {
            var oilPacket = await _unitOfWork.oilPacketsRepository.GetByIdAsync(id);
            if (oilPacket == null)
            {
                return BadRequest<OilPacketDto>($"Oil packet with ID {id} not found.");
            }

            var oilPacketDto = _mapper.Map<OilPacketDto>(oilPacket);
            oilPacketDto.ThumbnailBase64 = await ReadImageBase64Async(oilPacket.ThumbnailFileName);
            oilPacketDto.ImageBase64 = await ReadImageBase64Async(oilPacket.ImageFileName);
            oilPacketDto.ImageContentType = GetContentType(oilPacket.ImageFileName);
            return Success(oilPacketDto);
        }

        public async Task<BaseResponse<bool>> CreateOilPacketAsync(CreateOilPacketsRequest request)
        {
            var validationResult = await _createOilPacketValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest<bool>(string.Join("; ", errors));
            }

            var oilPacketEntity = _mapper.Map<OilPacket>(request);

            if (!string.IsNullOrEmpty(request.ImageBase64))
            {
                var imageError = SaveImage(oilPacketEntity, request.ImageBase64);
                if (imageError != null)
                {
                    return BadRequest<bool>(imageError);
                }
            }

            await _unitOfWork.oilPacketsRepository.AddAsync(oilPacketEntity);

            var result = await _unitOfWork.CommitChanges();

            if (!result)
            {
                DeleteImageFiles(new[] { oilPacketEntity.ImageFileName, oilPacketEntity.ThumbnailFileName });
                return BadRequest<bool>("Failed to create oil packet.");
            }

            return Success(true);
        }

        public async Task<BaseResponse<bool>> UpdateOilPacketAsync(UpdateOilPacketsRequest request)
        {
            var validationResult = await _updateOilPacketValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest<bool>(string.Join("; ", errors));
            }

            var oilPacketEntity = await _unitOfWork.oilPacketsRepository.GetByIdAsync(request.Id);
            if (oilPacketEntity == null)
            {
                return BadRequest<bool>("Oil packet not found.");
            }

            var imageChanged = !string.IsNullOrEmpty(request.ImageBase64);
            var previousFiles = new[] { oilPacketEntity.ImageFileName, oilPacketEntity.ThumbnailFileName };

            _mapper.Map(request, oilPacketEntity);

            if (imageChanged)
            {
                var imageError = SaveImage(oilPacketEntity, request.ImageBase64!);
                if (imageError != null)
                {
                    return BadRequest<bool>(imageError);
                }
            }

            await _unitOfWork.oilPacketsRepository.UpdateAsync(oilPacketEntity);

            var result = await _unitOfWork.CommitChanges();

            if (!result)
            {
                if (imageChanged)
                {
                    DeleteImageFiles(new[] { oilPacketEntity.ImageFileName, oilPacketEntity.ThumbnailFileName });
                }
                return BadRequest<bool>("Failed to update oil packet.");
            }

            if (imageChanged)
            {
                DeleteImageFiles(previousFiles.Except(new[] { oilPacketEntity.ImageFileName, oilPacketEntity.ThumbnailFileName }));
            }

            return Success(true);
        }

        public async Task<BaseResponse<bool>> DeleteOilPacketAsync(Guid id)
        {
            var oilPacketEntity = await _unitOfWork.oilPacketsRepository.GetByIdAsync(id);

            if (oilPacketEntity == null)
            {
                return BadRequest<bool>("Oil packet not found.");
            }

            var imageFiles = new[] { oilPacketEntity.ImageFileName, oilPacketEntity.ThumbnailFileName };

            await _unitOfWork.oilPacketsRepository.DeleteAsync(oilPacketEntity.Id);

            var result = await _unitOfWork.CommitChanges();
            if (!result)
            {
                return BadRequest<bool>("Failed to delete oil packet.");
            }

            DeleteImageFiles(imageFiles);

            return Success(true);
        }

        #endregion

        #region Helpers
        private string ImagesFolderPath => Path.Combine(_environment.WebRootPath, ImagesFolder);

        // Writes the original image and its thumbnail under the packet Id and sets the file names on the entity.
        // Returns an error message, or null on success. Nothing is written when the image is rejected.
        private string? SaveImage(OilPacket oilPacketEntity, string imageBase64)
        {
            var bytes = OilPacketImageRules.Decode(imageBase64);
            if (bytes == null)
            {
                return "Image must be valid base64 data.";
            }

            using var codec = SKCodec.Create(new MemoryStream(bytes));
            if (codec?.EncodedFormat is not (SKEncodedImageFormat.Jpeg or SKEncodedImageFormat.Png or SKEncodedImageFormat.Webp))
            {
                return "Image must be a JPG, PNG or WEBP file.";
            }

            using var original = SKBitmap.Decode(bytes);
            if (original == null)
            {
                return "Image could not be read.";
            }

            var extension = codec.EncodedFormat == SKEncodedImageFormat.Jpeg ? ".jpg"
                : codec.EncodedFormat == SKEncodedImageFormat.Png ? ".png"
                : ".webp";
            var fileName = $"{oilPacketEntity.Id}{extension}";
            var thumbnailFileName = $"{oilPacketEntity.Id}_thumb.jpg";

            var scale = Math.Min(1f, (float)ThumbnailSize / Math.Max(original.Width, original.Height));
            var thumbnailWidth = Math.Max(1, (int)Math.Round(original.Width * scale));
            var thumbnailHeight = Math.Max(1, (int)Math.Round(original.Height * scale));
            using var thumbnail = original.Resize(new SKImageInfo(thumbnailWidth, thumbnailHeight), SKSamplingOptions.Default);
            if (thumbnail == null)
            {
                return "Image could not be resized.";
            }

            using var thumbnailImage = SKImage.FromBitmap(thumbnail);
            using var thumbnailData = thumbnailImage.Encode(SKEncodedImageFormat.Jpeg, ThumbnailQuality);

            Directory.CreateDirectory(ImagesFolderPath);
            File.WriteAllBytes(Path.Combine(ImagesFolderPath, fileName), bytes);
            using (var thumbnailStream = File.Create(Path.Combine(ImagesFolderPath, thumbnailFileName)))
            {
                thumbnailData.SaveTo(thumbnailStream);
            }

            oilPacketEntity.ImageFileName = fileName;
            oilPacketEntity.ThumbnailFileName = thumbnailFileName;
            return null;
        }

        private async Task<string?> ReadImageBase64Async(string? fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return null;
            }

            var path = Path.Combine(ImagesFolderPath, fileName);
            if (!File.Exists(path))
            {
                return null;
            }

            var bytes = await File.ReadAllBytesAsync(path);
            return Convert.ToBase64String(bytes);
        }

        private static string? GetContentType(string? fileName)
        {
            return Path.GetExtension(fileName)?.ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                _ => null
            };
        }

        private void DeleteImageFiles(IEnumerable<string?> fileNames)
        {
            foreach (var fileName in fileNames.Where(file => !string.IsNullOrEmpty(file)))
            {
                var path = Path.Combine(ImagesFolderPath, fileName!);
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
        #endregion
    }
    #endregion
}
