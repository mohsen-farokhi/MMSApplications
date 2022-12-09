using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace ServiceHost.Conventions;

public class CqsModelConvention : IApplicationModelConvention
{
    private const string Query = "QueryController";
    public void Apply(ApplicationModel application)
    {
        var queryControllers = application.Controllers
            .Where(c => c.ControllerType.Name.EndsWith
                (Query, StringComparison.OrdinalIgnoreCase));

        foreach (var controller in queryControllers)
        {
            foreach (var selectorModel in controller.Selectors
                .Where(x => x.AttributeRouteModel != null))
            {
                selectorModel.AttributeRouteModel =
                    new AttributeRouteModel
                    {
                        Template = 
                        "api/" + controller.ControllerType.Name.Replace
                        (Query, "", StringComparison.OrdinalIgnoreCase)
                    };
            }
        }
    }
}
