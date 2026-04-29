using System.ComponentModel.DataAnnotations;
using LoanOnboarding.Abstraction;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace LoanOnboarding.Service
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userrepository;
        private readonly IKycRepository _kycrepository;
        private readonly IVerificationRepository _verificationRepository;
        private readonly IOtpRepository _otpRepository;
        private readonly IFinalStatusRepository _finalStatusRepository;

        public AuthService(
            IUserRepository userRepository,
            IKycRepository kycrepository,
            IVerificationRepository verificationRepository,
            IOtpRepository otpRepository,
            IFinalStatusRepository finalStatusRepository)
        {
            _userrepository = userRepository;
            _kycrepository = kycrepository;
            _verificationRepository = verificationRepository;
            _otpRepository = otpRepository;
            _finalStatusRepository = finalStatusRepository;
        }

        // -------------------------------
        // CREATE USER 
        // -------------------------------
        public async Task<OnboardingResponse> CreateUser(OnboardingRequest req)
        {
            try
            {
                var existingUser = await _userrepository.GetUserByName(req.Name);

                if (existingUser != null)
                {
                    return new OnboardingResponse
                    {
                        Name = existingUser.UserName,
                        userId = existingUser.Id,
                        OnboardingMessage = "User already exists"
                    };
                }

                if (string.IsNullOrWhiteSpace(req.Password))
                {
                    return new OnboardingResponse
                    {
                        Name = req.Name,
                        OnboardingMessage = "Password is required"
                    };
                }

                var user = new User
                {
                    UserName = req.Name,
                    Password = req.Password,
                    Age = req.Age
                };

                await _userrepository.CreateUser(user);

                return new OnboardingResponse
                {
                    Name = user.UserName,
                    userId = user.Id,
                    OnboardingMessage = "User created successfully"
                };
            }
            catch (Exception ex)
            {
                return new OnboardingResponse
                {
                    Name = req?.Name,
                    OnboardingMessage = $"Error creating user: {ex.Message}"
                };
            }
        }

        // -------------------------------
        // LOGIN VALIDATION
        // -------------------------------
        public async Task<User?> ValidateUser(string userName, string password)
        {
            try
            {
                var user = await _userrepository.GetUser(userName);

                if (user != null && user.Password == password)
                    return user;

                return null;
            }
            catch
            {
                return null;
            }
        }

        // -------------------------------
        // PAN VALIDATION
        // -------------------------------
        private bool ValidatePan(KycRequest req, string userName)
        {
            var pan = req.PanNumber;
            if (string.IsNullOrWhiteSpace(pan) || pan.Length != 10) return false;

            pan = pan.ToUpper();
            for (int i = 0; i < 3; i++)
            {
                if (!char.IsLetter(pan[i])) return false;
            }

            char fourth = pan[3];
            char[] validFourth = { 'P', 'F', 'C', 'A', 'T', 'L', 'J', 'G', 'H' };
            if (!validFourth.Contains(fourth)) return false;

            string[] nameParts = userName.Trim().Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
            if (nameParts.Length == 0) return false;
            string lastName = nameParts[^1];

            if (pan[4] != char.ToUpper(lastName[0]))
                return false;

            for (int i = 5; i < 9; i++)
            {
                if (!char.IsDigit(pan[i])) return false;
            }

            if (!char.IsLetter(pan[9])) return false;

            return true;
        }

        // -------------------------------
        // AADHAAR VALIDATION
        // -------------------------------
        private bool ValidateAadhar(KycRequest req)
        {
            var aadhar = req.AadharNumber;
            if (string.IsNullOrWhiteSpace(aadhar) || aadhar.Length != 12) return false;
            if (aadhar[0] == '0' || aadhar[0] == '1') return false;

            for (int i = 0; i < 12; i++)
            {
                if (!char.IsDigit(aadhar[i])) return false;
            }

            return true;
        }

        // -------------------------------
        // GENERATE OTP
        // -------------------------------
        public string GenerateOTP()
        {
            Random random = new Random();
            return random.Next(1000, 9999).ToString();
        }

        public async Task SendOTPEmail(string email, string OTP)
        {
            var apikey = "";
            var client = new SendGridClient(apikey);
            var from = new EmailAddress("sneha.kashyap@lendfoundry.com", "Loan verification Portal");
            var to = new EmailAddress(email);
            var subject = "Aadhar Verification OTP";
            var plainText = $"Your Verification OTP is: {OTP}";
            var htmlContent = $"<strong>Your OTP is: {OTP}</strong>";
            var msg = MailHelper.CreateSingleEmail(from, to, subject, plainText, htmlContent);
            await client.SendEmailAsync(msg);
        }

        // -------------------------------
        // KYC VERIFICATION
        // -------------------------------
        public async Task<KycResult> KycVerification(string userId, KycRequest req)
        {
            try
            {
                bool verified = true;
                string message = "KYC successful";

                var emailValidator = new EmailAddressAttribute();

                // -----------------------------
                // Email Validation
                // -----------------------------
                if (!emailValidator.IsValid(req.Email))
                {
                    verified = false;
                    message = "Invalid email format";
                }

                // -----------------------------
                // PAN Validation
                // -----------------------------
                if (string.IsNullOrWhiteSpace(req.PanNumber))
                {
                    verified = false;
                    message = "PAN number is required";
                }
                else if (!ValidatePan(req, req.Name))
                {
                    verified = false;
                    message = "Invalid PAN format";
                }

                // -----------------------------
                // Aadhaar Validation
                // -----------------------------
                if (string.IsNullOrWhiteSpace(req.AadharNumber))
                {
                    verified = false;
                    message = "Aadhaar number is required";
                }
                else if (!ValidateAadhar(req))
                {
                    verified = false;
                    message = "Invalid Aadhaar number";
                }

                // -----------------------------
                // Ensure user exists
                // -----------------------------
                var existingUser = await _userrepository.GetUserByName(req.Name);

                if (existingUser == null)
                {
                    existingUser = new User
                    {
                        UserName = req.Name,
                        Password = "default123"
                    };

                    await _userrepository.CreateUser(existingUser);
                }

                userId = existingUser.Id;

                // -----------------------------
                // Store KYC in DB ALWAYS
                // -----------------------------
                var kyc = new Kyc
                {
                    UserId = userId,
                    Name = req.Name,
                    Email = req.Email,
                    PanNumber = req.PanNumber,
                    AadharNumber = req.AadharNumber,
                    CreatedAt = DateTime.UtcNow,
                    IsVerified = verified,
                    Message = message
                };

                await _kycrepository.CreateKyc(kyc);

                return new KycResult
                {
                    Verified = verified,
                    Message = message
                };
            }
            catch (Exception ex)
            {
                return new KycResult
                {
                    Verified = false,
                    Message = $"KYC verification failed: {ex.Message}"
                };
            }
        }

        // -------------------------------
        // OTHER VERIFICATION
        // -------------------------------
        public async Task<VerificationResult> Verification(string userId, VerificationRequest req)
        {
            try
            {
                bool approved = true;
                string message = "Verification successful";

                var emailValidator = new EmailAddressAttribute();

                // -----------------------------
                // Email validation
                // -----------------------------
                if (!emailValidator.IsValid(req.Email))
                {
                    approved = false;
                    message = "Invalid email format";
                }

                // -----------------------------
                // Age validation
                // -----------------------------
                if (req.Age < 21)
                {
                    approved = false;
                    message = "Age must be at least 21";
                }

                // -----------------------------
                // Income validation
                // -----------------------------
                if (req.Income < 25000)
                {
                    approved = false;
                    message = "Income must be at least 25000";
                }

                // -----------------------------
                // Credit Score validation
                // -----------------------------
                if (req.CreditScore < 650)
                {
                    approved = false;
                    message = "Credit score must be at least 650";
                }

                // -----------------------------
                // Store in DB ALWAYS
                // -----------------------------
                var verify = new Verify
                {
                    userid = userId,
                    Email = req.Email,
                    age = req.Age,
                    income = req.Income,
                    creditscore = req.CreditScore,
                    isVerified = approved,
                    Message = message
                };

                await _verificationRepository.Update(verify);

                return new VerificationResult
                {
                    isverified = approved
                };
            }
            catch (Exception ex)
            {
                return new VerificationResult
                {
                    isverified = false
                };
            }
        }

        private async Task UpdateFinalStatus(string userId)
        {
            var latestKyc = await _kycrepository.GetLatestByUserId(userId);
            var latestVerification = await _verificationRepository.GetLatestByUserId(userId);

            bool kycPassed = latestKyc?.IsVerified ?? false;
            bool verificationPassed = latestVerification?.isVerified ?? false;

            bool finalStatus = kycPassed && verificationPassed;

            var status = new FinalStatus
            {
                UserId = userId,
                KycVerified = kycPassed,
                VerificationVerified = verificationPassed,
                FinalStatusValue = finalStatus
            };

            await _finalStatusRepository.CreateOrUpdate(status);
        }

        public async Task<FinalStatusResponse> GetFinalStatus(FinalStatusRequest req)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(req.Name))
                {
                    return new FinalStatusResponse
                    {
                        email = req.Email,
                        finalStatus = false,
                        message = "Name is required"
                    };
                }

                if (string.IsNullOrWhiteSpace(req.Email))
                {
                    return new FinalStatusResponse
                    {
                        email = req.Email,
                        finalStatus = false,
                        message = "Email is required"
                    };
                }

                var emailValidator = new EmailAddressAttribute();

                if (!emailValidator.IsValid(req.Email))
                {
                    return new FinalStatusResponse
                    {
                        email = req.Email,
                        finalStatus = false,
                        message = "Invalid email format"
                    };
                }

                if (req.Age <= 0)
                {
                    return new FinalStatusResponse
                    {
                        email = req.Email,
                        finalStatus = false,
                        message = "Age must be valid"
                    };
                }

                if (req.Income <= 0)
                {
                    return new FinalStatusResponse
                    {
                        email = req.Email,
                        finalStatus = false,
                        message = "Income must be valid"
                    };
                }

                if (req.CreditScore <= 0)
                {
                    return new FinalStatusResponse
                    {
                        email = req.Email,
                        finalStatus = false,
                        message = "Credit score must be valid"
                    };
                }

                string userId = null;

                var user = await _userrepository.GetUserByName(req.Name);

                if (user == null)
                {
                    user = new User
                    {
                        UserName = req.Name,
                        Password = "default123",
                        Age = req.Age
                    };

                    await _userrepository.CreateUser(user);
                }

                userId = user.Id;

                var kycResult = await KycVerification(userId, new KycRequest
                {
                    Name = req.Name,
                    Email = req.Email,
                    PanNumber = req.PanNumber,
                    AadharNumber = req.AadharNumber
                });

                var verifyResult = await Verification(userId, new VerificationRequest
                {
                    Name = req.Name,
                    Email = req.Email,
                    Age = req.Age,
                    Income = req.Income,
                    CreditScore = req.CreditScore
                });

                await UpdateFinalStatus(userId);

                bool finalStatus = kycResult.Verified && verifyResult.isverified;

                return new FinalStatusResponse
                {
                    email = req.Email,
                    finalStatus = finalStatus,
                    message = finalStatus ? "Loan Approved" : "Loan Rejected"
                };
            }
            catch (Exception ex)
            {
                return new FinalStatusResponse
                {
                    email = req?.Email,
                    finalStatus = false,
                    message = $"Error processing request: {ex.Message}"
                };
            }
        }


    }

}