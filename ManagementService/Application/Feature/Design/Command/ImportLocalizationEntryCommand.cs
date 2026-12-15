using Microsoft.AspNetCore.Http;

namespace Application.Feature.Design.Command
{
    public class ImportLocalizationEntryCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public IFormFile File { get; }
        #endregion

        public ImportLocalizationEntryCommand(
            IFormFile file)
        {
            File = file;
        }

        #region Methods
        #endregion
    }
}