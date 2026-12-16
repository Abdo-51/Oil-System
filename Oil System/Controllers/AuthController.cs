using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Oil_System.Contract;
using Oil_System.Contract.Request.Authentcation;
using Oil_System.Resource.Authentication;
using Oil_System.Service;

namespace Oil_System.Controllers
{
    [Authorize]
    [ApiController]
    public class AuthController : AppControllerBase
    {
        #region Fields
        private readonly IAuthenticationService _authenticationService;
        private readonly IValidator<RegisterRequest> _validator;
        private readonly IValidator<ChangeStatusRequest> _changeStatusValidator;
        #endregion

        #region Constructors
        public AuthController(IAuthenticationService authenticationService, IValidator<RegisterRequest> validator, IValidator<ChangeStatusRequest> changeStatusValidator)
        {
            _authenticationService = authenticationService;
            _validator = validator;
            _changeStatusValidator = changeStatusValidator;
        }
        #endregion

        #region Methods

        [HttpPost(ApiRoute.Account.GetAllUsers)]
        public async Task<IActionResult> GetAllUsersAsync(UsersSearch request)
        {
            var result = await _authenticationService.GetUsersAsync(request);
            return GenericResult(result);
        }

        [HttpPost(ApiRoute.Account.GetById)]
        public async Task<IActionResult> GetUserByIdAsync(Guid id)
        {
            var result = await _authenticationService.GetUserByIdAsync(id);
            return GenericResult(result);
        }

        [HttpPost(ApiRoute.Account.Register)]
        public async Task<IActionResult> CreateUserAsync(RegisterRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(err => new
                {
                    PropertyName = err.PropertyName,
                    ErrorMessage = err.ErrorMessage
                }));
            }

            var result = await _authenticationService.CreateAccountAsync(request);
            return GenericResult(result);
        }

        [AllowAnonymous]
        [HttpPost(ApiRoute.Account.Login)]
        public async Task<IActionResult> LoginUserAsync(LoginRequest request)
        {
            var result = await _authenticationService.LoginAsync(request);
            return GenericResult(result);
        }

        [HttpPost(ApiRoute.Account.UpdateStatus)]
        public async Task<IActionResult> UpdateStatusAsync(ChangeStatusRequest request)
        {
            var validationResult = await _changeStatusValidator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(err => new
                {
                    PropertyName = err.PropertyName,
                    ErrorMessage = err.ErrorMessage
                }));
            }

            var result = await _authenticationService.ChangeStatusAsync(request);
            return GenericResult(result);
        }

        [HttpPost(ApiRoute.Account.UpdateUser)]
        public async Task<IActionResult> UpdateUserAsync(AppUserDto request)
        {
            var result = await _authenticationService.UpdateUserAsync(request);
            return GenericResult(result);
        }

        [HttpPost(ApiRoute.Account.Delete)]
        public async Task<IActionResult> DeleteUserAsync(Guid id)
        {
            var result = await _authenticationService.DeleteUserAsync(id);
            return GenericResult(result);
        }
        #endregion
    }
}