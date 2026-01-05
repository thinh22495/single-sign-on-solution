using AutoMapper;
using Models.Entities;
using Repositories.Extensions;
using Repositories.Interfaces;
using Repositories.SSOServices.Interfaces;
using System;
using System.Linq;

namespace Repositories.SSOServices
{
    public class AccServiceServices : BaseService, IAccServiceServices
    {
        private readonly IRepository<OrganizationInfo> _organizationInfoRepository;
        private readonly IRepository<AccService> _accServiceRepository;

        public AccServiceServices(IUnitOfWork _unitOfWork, IMapper _mapper) : base(_unitOfWork, _mapper)
        {
            _organizationInfoRepository = _unitOfWork.GetRepository<OrganizationInfo>();
            _accServiceRepository = _unitOfWork.GetRepository<AccService>();
        }


        public AccService GetServiceInfoByCity(Guid cityId)
        {
            var city = _organizationInfoRepository.GetQuery().ExcludeSoftDeleted().Where(x => x.id == cityId).FirstOrDefault();

            if (city == null)
                return null;

            var accServiceInfo = _accServiceRepository.GetQuery().ExcludeSoftDeleted().Where(x => x.id == city.acc_service_id).FirstOrDefault();

            return accServiceInfo;
        }
    }
}
