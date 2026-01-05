using Models.Entities;
using System;

namespace Repositories.SSOServices.Interfaces
{
    public interface IAccServiceServices
    {
        AccService GetServiceInfoByCity(Guid cityId);
    }
}