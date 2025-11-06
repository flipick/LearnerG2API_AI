using System.Net;
using CLLearnLiteAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CLLearnLiteAPI.Helpers;

public static class ValidationHelper
{
    public static IActionResult ValidationErrorResponse(this ControllerBase controller)
    {

        var errors = controller.ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
        var result = controller.BadRequest(
            new APIResponse<object>(HttpStatusCode.BadRequest, "Validation Error", errors, true)
        );
        return controller.BadRequest(result);

    }

}