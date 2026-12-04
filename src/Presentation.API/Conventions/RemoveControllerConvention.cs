using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace Presentation.API.Conventions;

/// <summary>
/// Quita un controlador del pipeline MVC. Se usa para que <c>DiagnosticsController</c>
/// no exista fuera de Development.
/// </summary>
internal sealed class RemoveControllerConvention : IApplicationModelConvention
{
    private readonly Type _controllerType;

    public RemoveControllerConvention(Type controllerType)
    {
        _controllerType = controllerType;
    }

    public void Apply(ApplicationModel application)
    {
        var controller = application.Controllers
            .FirstOrDefault(c => c.ControllerType == _controllerType);

        if (controller is not null)
        {
            application.Controllers.Remove(controller);
        }
    }
}
