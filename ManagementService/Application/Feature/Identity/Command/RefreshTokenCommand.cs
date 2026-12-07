using Contract.DTO.Feature.Identity.Command;

namespace Application.Feature.Identity.Command
{
    public class RefreshTokenCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public RefreshTokenDTO DTO { get; }
        #endregion

        public RefreshTokenCommand(
            RefreshTokenDTO dto)
        {
            DTO = dto;
        }

        #region Methods
        #endregion
    }
}