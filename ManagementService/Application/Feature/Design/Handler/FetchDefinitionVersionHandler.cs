using Application.Feature.Abstraction;
using Application.Feature.Design.Command;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Contract;

namespace Application.Feature.Design.Handler
{
    public class FetchDefinitionVersionHandler : IHandler<FetchDefinitionVersionCommand, long>
    {
        #region Attributes
        private readonly IUnitOfWork uow;
        #endregion

        #region Properties
        #endregion

        public FetchDefinitionVersionHandler(
            IUnitOfWork uow)
        {
            this.uow = uow;
        }

        #region Methods
        public async Task<long> Handle(
            FetchDefinitionVersionCommand command)
        {
            var definitionVersionLogRepo = uow.GetRepository<IDefinitionVersionLogRepository>();
            var latest = await definitionVersionLogRepo.GetLatest(Constraint.GLOBAL_DEFINITION_VERSION);
            return latest?.Version ?? 0;
        }
        #endregion
    }
}