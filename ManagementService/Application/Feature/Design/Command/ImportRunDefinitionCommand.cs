using Microsoft.AspNetCore.Http;

namespace Application.Feature.Design.Command
{
    public class ImportRunDefinitionCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public IFormFile File { get; }
        #endregion

        public ImportRunDefinitionCommand(
            IFormFile file)
        {
            File = file;
        }

        #region Methods
        #endregion
    }
}
