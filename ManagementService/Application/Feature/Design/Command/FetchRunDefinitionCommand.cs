using Contract.DTO.Feature.Design.Command;

namespace Application.Feature.Design.Command
{
    public class FetchRunDefinitionCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public string UserID { get; }
        public RunDefinitionQueryDTO Queries { get; }
        #endregion

        public FetchRunDefinitionCommand(
            string userId,
            RunDefinitionQueryDTO queries)
        {
            UserID = userId;
            Queries = queries;
        }

        #region Methods
        #endregion
    }
}