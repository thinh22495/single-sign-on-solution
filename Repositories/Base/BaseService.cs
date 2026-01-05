using AutoMapper;
using Repositories.Interfaces;

namespace Repositories
{
    public class BaseService : IBaseService
    {
        protected IMapper _mapper { get; set; }
        protected IUnitOfWork _unitOfWork { get; set; }

        public BaseService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public BaseService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
    }
}
