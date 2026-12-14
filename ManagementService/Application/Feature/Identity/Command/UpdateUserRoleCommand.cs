using Contract.Enum.IdentityDomain;

namespace Application.Feature.Identity.Command
{
    public class UpdateUserRoleCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public string AdminID { get; }
        public string UserID { get; }
        public Role Role { get; }
        #endregion

        public UpdateUserRoleCommand(
            string adminId,
            string userId,
            Role role)
        {
            AdminID = adminId;
            UserID = userId;
            Role = role;
        }

        #region Methods
        #endregion
    }
}
