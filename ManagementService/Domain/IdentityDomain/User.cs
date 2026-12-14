using Contract.Enum.IdentityDomain;
using Domain.DomainException;
using ResponseCode;

namespace Domain.IdentityDomain
{
    public class User
    {
        #region Attributes
        #endregion

        #region Properties
        public string ID { get; private set; } = string.Empty;
        public Role Role { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public DateTime? Dob { get; private set; }
        public string? Gender { get; private set; }
        public string? Email { get; private set; }
        public string? PasswordHash { get; private set; }
        public string? GoogleID { get; private set; }
        public string? RefreshToken { get; private set; }
        public DateTime? RefreshTokenExpiry { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime LastLogin { get; private set; }
        public bool IsActive { get; private set; } = true;
        public string? DeactivationReason { get; private set; }

        public List<UserTransaction> Transactions { get; private set; } = new();
        #endregion

        protected User() { }

        public User(
            string id,
            string name,
            Role role,
            Password? password = null,
            string? email = null,
            string? googleId = null)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new BadRequest(
                    DomainCode.UserCode.InvalidId,
                    "User registration failed. ID cannot be null or empty.");

            if (string.IsNullOrWhiteSpace(name))
                throw new BadRequest(
                    DomainCode.UserCode.InvalidName,
                    $"User registration failed for ID: '{id}'. Name cannot be null or empty.");

            if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(googleId))
                throw new BadRequest(
                    DomainCode.UserCode.MissingAuth,
                    $"User registration failed for ID: '{id}', Name: '{name}'. Requires either an Email or Google ID.");

            ID = id;
            Role = role;
            Name = name;
            Email = email;
            PasswordHash = password?.Hash;
            GoogleID = googleId;
            CreatedAt = DateTime.UtcNow;
            LastLogin = DateTime.UtcNow;
        }

        #region Methods
        public void VerifyPassword(
            string plainPassword)
        {
            if (PasswordHash == null)
                throw new Unauthorized(
                    DomainCode.UserCode.PasswordNotSet,
                    $"Authentication failed. No password hash is associated with User ID: '{ID}' ({Name}).");

            var password = Password.FromHash(PasswordHash);

            if (!password.Verify(plainPassword))
                throw new Unauthorized(
                    DomainCode.UserCode.InvalidCredentials,
                    $"Authentication failed. Invalid credentials provided for User ID: '{ID}' ({Name}).");
        }

        public void UpdateLastLogin()
        {
            if (!IsActive)
                throw new Unauthorized(
                    DomainCode.UserCode.AccountDeactivated,
                    // Shown to the player as is (the client displays this code's message), so it names the id to give a moderator
                    $"Contact to moderator to activate your id: {ID}");
            LastLogin = DateTime.UtcNow;
        }

        public void Deactivate(
            string? reason)
        {
            var trimmed = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
            if (trimmed?.Length > 500)
                throw new BadRequest(
                    DomainCode.UserCode.InvalidDeactivationReason,
                    $"Deactivation failed for User ID: '{ID}' ({Name}). Reason must be at most 500 characters. Length: {trimmed.Length}");

            IsActive = false;
            DeactivationReason = trimmed;

            // Drop the session so the user cannot refresh their way back in
            RefreshToken = null;
            RefreshTokenExpiry = null;
        }

        public void Activate()
        {
            IsActive = true;
            DeactivationReason = null;
        }

        public void SetRefreshToken(
            string token,
            DateTime expiry)
        {
            RefreshToken = token;
            RefreshTokenExpiry = expiry;
        }

        public void ValidateRefreshToken(
            string token,
            DateTime now)
        {
            if (RefreshToken != token)
                throw new Unauthorized(
                    DomainCode.UserCode.InvalidRefreshToken,
                    $"Session validation failed. The provided refresh token is invalid for User ID: '{ID}' ({Name}).");

            if (!RefreshTokenExpiry.HasValue || RefreshTokenExpiry <= now)
                throw new Unauthorized(
                    DomainCode.UserCode.ExpiredRefreshToken,
                    $"Session validation failed. The refresh token has expired for User ID: '{ID}' ({Name}).");
        }

        public void ChangePassword(
            string currentPassword,
            string newPassword)
        {
            // BadRequest, not Unauthorized: a 401 would make clients drop the session
            if (PasswordHash == null)
                throw new BadRequest(
                    DomainCode.UserCode.PasswordNotSet,
                    "This account signs in with Google and has no password.");

            var password = Password.FromHash(PasswordHash);
            if (!password.Verify(currentPassword ?? string.Empty))
                throw new BadRequest(
                    DomainCode.UserCode.WrongCurrentPassword,
                    $"Password change failed for User ID: '{ID}' ({Name}). The current password is incorrect.");

            if (password.Verify(newPassword ?? string.Empty))
                throw new BadRequest(
                    DomainCode.UserCode.SamePassword,
                    $"Password change failed for User ID: '{ID}' ({Name}). The new password matches the current one.");

            PasswordHash = Password.Create(newPassword!).Hash;
        }

        public void ChangeRole(
            Role role)
        {
            if (!System.Enum.IsDefined(typeof(Role), role))
                throw new BadRequest(
                    DomainCode.UserCode.RoleInvalid,
                    $"Role change failed for User ID: '{ID}' ({Name}). Role '{role}' is not defined.");

            if (Role == role)
                return;

            Role = role;

            // Old tokens carry the old role, so the user has to sign in again once the access token expires
            RefreshToken = null;
            RefreshTokenExpiry = null;
        }

        public void UpdateProfile(
            string? name,
            DateTime? dob,
            string? gender)
        {
            if (name != null)
            {
                if (string.IsNullOrWhiteSpace(name))
                    throw new BadRequest(
                        DomainCode.UserCode.InvalidName,
                        $"Profile update failed for User ID: '{ID}' ({Name}). Updated name cannot be empty.");

                Name = name;
            }

            if (dob.HasValue)
            {
                if (dob.Value == default)
                    throw new BadRequest(
                        DomainCode.UserCode.InvalidDob,
                        $"Profile update failed for User ID: '{ID}' ({Name}). Invalid date of birth provided.");

                Dob = dob.Value;
            }

            if (gender != null)
            {
                if (string.IsNullOrWhiteSpace(gender))
                    throw new BadRequest(
                        DomainCode.UserCode.InvalidGender,
                        $"Profile update failed for User ID: '{ID}' ({Name}). Updated gender cannot be empty.");

                Gender = gender;
            }
        }
        #endregion
    }

    public class Password
    {
        #region Attributes
        #endregion

        #region Properties
        public string Hash { get; private set; } = string.Empty;
        #endregion

        private Password() { }

        #region Methods
        public static Password Create(string plainPassword)
        {
            if (string.IsNullOrWhiteSpace(plainPassword))
                throw new BadRequest(
                    DomainCode.PasswordCode.PasswordRequired,
                    "Hashing execution halted. Plaintext password value is missing or empty.");

            var hash = BCrypt.Net.BCrypt.HashPassword(plainPassword);

            return new Password
            {
                Hash = hash
            };
        }

        public static Password FromHash(string hash)
        {
            return new Password
            {
                Hash = hash
            };
        }

        public bool Verify(string plainPassword)
        {
            return BCrypt.Net.BCrypt.Verify(plainPassword, Hash);
        }
        #endregion
    }
}