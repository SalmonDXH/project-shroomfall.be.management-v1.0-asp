using Contract.DTO.Feature.Identity.Command;

namespace Application.Feature.Identity.Command
{
    public class FetchUsersCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public UserQueryDTO Queries { get; }
        #endregion

        public FetchUsersCommand(
            UserQueryDTO queries)
        {
            Queries = queries;
        }

        #region Methods
        #endregion
    }
}
