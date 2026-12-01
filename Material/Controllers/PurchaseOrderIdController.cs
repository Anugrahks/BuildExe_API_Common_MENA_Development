using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BuildExeMaterialServices.Repository;
using BuildExeMaterialServices.Models;
using System.Transactions;
using Microsoft.AspNetCore.Authorization;
using BuildExeMaterialServices.Library;

namespace BuildExeMaterialServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseOrderIdController : ControllerBase
    {
        private readonly IPurchaseOrderRepository _purchaseOrderRepository;
        private readonly IUserLogRepository _userLogRepository;
        private readonly IMdHashValidator _mdHashValidator;
        public PurchaseOrderIdController(IPurchaseOrderRepository purchaseOrderRepository, IUserLogRepository userLogRepository, IMdHashValidator mdHashValidator)
        {
            _purchaseOrderRepository = purchaseOrderRepository;
            _userLogRepository = userLogRepository;
            _mdHashValidator = mdHashValidator;
        }

        // GET: api/<TeamController>
        [HttpGet("{CompanyId}/{Branchid}")]
        [Authorize]
        public async Task<IActionResult> Get(int CompanyId, int Branchid, [FromHeader] string mdhash, [FromHeader] int User)
        {
            if (await _mdHashValidator.ValidateMdHashAsync(mdhash, User))
            {
                try
            {
                var material = await _purchaseOrderRepository.GetMaxOrderId (CompanyId, Branchid);
            return new OkObjectResult(material);
            }
                catch (Exception ex)
                {
                    return StatusCode(500, new
                    {
                        message = $"An error occurred: {ex.Message}",
                        statusCode = 0
                    });
                }
            }
            else
            {
                return Unauthorized("Invalid MdHash");
            }
        }
        [HttpGet("{CompanyId}/{Branchid}/{financialyear}")]
        // [Authorize]
        public async Task<IActionResult> Get(int CompanyId, int Branchid, int financialyear, [FromHeader] string mdhash, [FromHeader] int User)
        {
            // if (await _mdHashValidator.ValidateMdHashAsync(mdhash, User))
            {
                try
                {
                    var orderId = await _purchaseOrderRepository.GetMaxOrderId(CompanyId, Branchid, financialyear);
                    return new JsonResult(orderId);   // sends "LPO000865" as JSON
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new
                    {
                        message = $"An error occurred: {ex.Message}",
                        statusCode = 0
                    });
                }
            }
            // else
            // {
            //     return Unauthorized("Invalid MdHash");
            // }
        }


        [HttpGet("DeliveryOrder/{CompanyId}/{Branchid}/{financialyear}")]
        [Authorize]
        public async Task<IActionResult> GetMaxOrderIdDelivery(int CompanyId, int Branchid, int financialyear, [FromHeader] string mdhash, [FromHeader] int User)
        {
            if (await _mdHashValidator.ValidateMdHashAsync(mdhash, User))
            {
                try
                {
                    var material = await _purchaseOrderRepository.GetMaxOrderIdDelivery(CompanyId, Branchid, financialyear);
                    return new OkObjectResult(material);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new
                    {
                        message = $"An error occurred: {ex.Message}",
                        statusCode = 0
                    });
                }
            }
            else
            {
                return Unauthorized("Invalid MdHash");
            }
        }


        
    }
}
