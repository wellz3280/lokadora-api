using Microsoft.AspNetCore.Mvc;

namespace lokadora_api.Controllers
{
    public interface IAppController
    {
        Task<IActionResult> Handler();
    }
}
