using Microsoft.AspNetCore.Components;
using UI;

namespace Mobile;

public class BlazorAppRoot : IComponent
{
    private RenderHandle _renderHandle;

    public void Attach(RenderHandle renderHandle)
    {
        _renderHandle = renderHandle;
    }

    public Task SetParametersAsync(ParameterView parameters)
    {
        _renderHandle.Render(builder =>
        {
            builder.OpenComponent<Routes>(0);
            builder.CloseComponent();
        });

        return Task.CompletedTask;
    }
}