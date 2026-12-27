using AliArshadPro.ApplicationManager.Common.Interfaces;

namespace AliArshadPro.ApplicationManager.Application.Accounts;

public class AccountService : IAccountService
{
    //private readonly ICurrentUserService _currentUser;
    //private readonly IMapper _mapper;
    //private readonly ILogger<AccountService> _logger;
    //private readonly IIdentityService _identityService;
    //private readonly IAuthenticationService _tokenGenerator;
    //private readonly ICommonService _commonService;
    //private readonly IEmailSender _emailSender;
    //public AccountService(IMapper mapper, ILogger<AccountService> logger,
    //    IIdentityService identityService,
    //    IAuthenticationService tokenGenerator,
    //    ICommonService commonService,
    //    ICurrentUserService currentUser,
    //    IEmailSender emailSender
    //)
    //{
    //    _mapper = mapper;
    //    _logger = logger;
    //    _identityService = identityService;
    //    _tokenGenerator = tokenGenerator;
    //    _commonService = commonService;
    //    _currentUser = currentUser;
    //    _emailSender = emailSender;
    //}
    //public async Task<Response<AuthenticationResponseDto>> LoginAsync(AuthenticationRequestDto request)
    //{
    //    var user = await _identityService.FindByUserNameAsync(request.Username);
    //    if (await ValidateUser(request, user))
    //    {
    //        var userResponse = _tokenGenerator.GenerateUserToken(user!);
    //        MapUser(user, userResponse);
    //        return userResponse;
    //    }
    //    else
    //    {
    //        return new Response<AuthenticationResponseDto> { IsSuccess = false, Message = "Invalid Credentials", Result = null! };
    //    }
    //}

    //public async Task<bool> RegisterAsync(RegistrationRequestDto request)
    //{
    //    _logger.LogInformation($"{nameof(RegisterAsync)} method running");
    //    var userex = await GetUserByUsername(request.Email);
    //    if (userex != null)
    //    {
    //        return false;
    //    }
    //    var user = _mapper.Map<ApplicationUser>(request);
    //    user.SecurityStamp = Guid.NewGuid().ToString();
    //    var result = await _identityService.CreateUserAsync(user, request.Password);
    //    var currentUser = GetUserByUsername(request.Email).Result;
    //    _logger.LogInformation($"{nameof(RegisterAsync)} method executed");
    //    return true;
    //}
    //private async Task<bool> ValidateUser(AuthenticationRequestDto request, ApplicationUser? user)
    //{
    //    if (user == null)
    //        return false;

    //    var result = await _identityService.CheckPasswordAsync(user, request.Password);
    //    if (!result)
    //        return false;
    //    return true;
    //}

    //private async Task<ApplicationUser?> GetUserByUsername(string username)
    //{
    //    var user = new ApplicationUser();
    //    try
    //    {
    //        //user = await _userRepository.Table
    //        //    .FirstOrDefaultAsync(x => x.UserName == username);
    //    }
    //    catch (Exception ee)
    //    {

    //        throw;
    //    }
    //    return user;
    //}

    //private void MapUser(ApplicationUser user, Response<AuthenticationResponseDto> userResponse)
    //{
    //    var map = _mapper.Map<AuthenticationResponseDto>(user);
    //    var token = userResponse.Result.Token;
    //    userResponse.Result = map;
    //    userResponse.Result.Token = token;
    //}

    //public async Task<Response<bool>> UpdateProfileSettings(UpdateUserRequestDto request)
    //{
    //    var user = await _identityService.FindByIdAsync(_currentUser.UserId.ToString());
    //    string uniqueFileName = "";
    //    //if (request.ImageUrl != null)
    //    //{
    //    //    string FileName = request.ImageUrl.FileName;
    //    //    uniqueFileName = Guid.NewGuid().ToString() + FileName;
    //    //    var imagePath = Path.Combine(Directory.GetCurrentDirectory() + ApplicationConstants.ImageRootPath, uniqueFileName);
    //    //    request.ImageUrl.CopyTo(new FileStream(imagePath, FileMode.Create));
    //    //    user.ProfileImage = uniqueFileName == "" ? user.ProfileImage : uniqueFileName;
    //    //} 
    //    //user.DateOfBirth = request.DateOfBirth; 

    //    //user.FirstName = request.FirstName;
    //    //user.LastName = request.LastName;
    //    ////  _mapper.Map(request, user);
    //    //var result = await _userRepository.Update(user); 
    //    return new Response<bool> { IsSuccess = false, Message = "User Updated" };
    //}

    //public async Task<Response<GetProfileSettingsDto>> GetProfileSettings()
    //{
    //    var user = await _identityService.FindByIdAsync(_currentUser.UserId.ToString());
    //    var result = _mapper.Map<GetProfileSettingsDto>(user);
    //    return new Response<GetProfileSettingsDto>
    //    {
    //        IsSuccess = true,
    //        Message = "data fetched",
    //        Result = result
    //    };
    //}

    //public async Task<Response<GetUserDetailsResponseDto>> GetUserDetails()
    //{
    //    var user = await _identityService.FindByIdAsync(_currentUser.UserId.ToString());
    //    var result = _mapper.Map<GetUserDetailsResponseDto>(user);
    //    return new Response<GetUserDetailsResponseDto>
    //    {
    //        IsSuccess = true,
    //        Message = "user details fetched",
    //        Result = result
    //    };
    //}

    //public async Task<Response<bool>> ChangePassword(PasswordResetRequestDto request)
    //{
    //    var user = await _identityService.FindByIdAsync(_currentUser.UserId.ToString());
    //    if (user != null)
    //    {
    //        var isOldPasswordOk = await _identityService.CheckPasswordAsync(user, request.OldPassword);
    //        if (isOldPasswordOk)
    //        {
    //            var result = await _identityService.ChangePasswordAsync(user, request.OldPassword, request.NewPassword);
    //            if (result.Succeeded)
    //            {
    //                return new Response<bool> { IsSuccess = true, Message = "Password Changed Successfully", Result = true };
    //            }
    //            else
    //            {
    //                return new Response<bool> { IsSuccess = false, Message = result.Errors.FirstOrDefault()!.Description, Result = false };
    //            }
    //        }
    //        else
    //        {
    //            return new Response<bool> { IsSuccess = false, Message = "Wrong Username Passsword Combination", Result = true };
    //        }
    //    }
    //    else
    //    {
    //        return new Response<bool> { IsSuccess = false, Result = false, Message = "Un Authorized" };
    //    }
    //}

    //public async Task<Response<bool>> ForgotPassword(ForgotPasswordRequestDto request)
    //{
    //    var user = GetUserByUsername(request.Email);
    //    var result = await _emailSender.SendForgotPasswordEmail(_identityService.GeneratePasswordResetTokenAsync(user.Result!).Result, request.Email);
    //    return new Response<bool> { IsSuccess = true, Result = result, Message = "Forgot Password Email Sent" };
    //}

    //public async Task<Response<bool>> ResetPassword(ResetPasswordRequestDto request)
    //{
    //    var user = await GetUserByUsername(request.Email);
    //    var resetPassResult = await _identityService.ResetPasswordAsync(user!, request.Token, request.Password);

    //    if (!resetPassResult.Succeeded)
    //    {
    //        return new Response<bool>
    //        {
    //            IsSuccess = false,
    //            Message = "Something went wrong",
    //            Errors = resetPassResult.Errors.Select(c => c.Description).ToList()
    //        };
    //    }

    //    return new Response<bool> { IsSuccess = true, Message = "Password changed successfully", Result = true };
    //}
}