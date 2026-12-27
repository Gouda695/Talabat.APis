
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using Talabat.APis.Errors;
using Talabat.APis.Helpers;
using Talabat.Core;
using Talabat.Core.Repositories;
using Talabat.Core.Services;
using Talabat.Repository;
using Talabat.Service;

namespace Talabat.APis.Extentions
{
    public static class ApplicationServiceExtention
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection Services)
        {
            Services.AddScoped<IPaymentService, PaymentService>();

            Services.AddScoped <IUnitOfWork, UnitOfWork>();
            Services.AddScoped<IOrderService, OrderService>();

            Services.AddScoped<IBasketRepository, BasketRepository>();
            Services.AddSingleton<IResponseCacheService, ResponseCacheService>();
            //Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
           
            Services.AddAutoMapper(typeof(MappingProfile));
            Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = (actionContext) =>
                {
                    var errors = actionContext.ModelState
                    .Where(P => P.Value.Errors.Count > 0)
                    .SelectMany(P => P.Value.Errors)
                    .Select(E => E.ErrorMessage).ToList();

                    var ValidetionErrorResponse = new ApiValidationErrorResponce()
                    {
                        Errors = errors
                    };
                    return new BadRequestObjectResult(ValidetionErrorResponse);
                };
            }
            );
            return Services;
        }
    }
}
