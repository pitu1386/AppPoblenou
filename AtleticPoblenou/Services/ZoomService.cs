using Microsoft.JSInterop;

namespace AtleticPoblenou.Services;

/// <summary>
/// Escala de visualización tipo zoom del navegador (100%, 90%, 80%, 70%).
/// El zoom en &lt;html&gt; y la persistencia en localStorage los gestiona window.apnZoom (index.html).
/// </summary>
public class ZoomService
{
    public const int DefaultScale = 100;
    public static readonly int[] AllowedScales = [100, 90, 80, 70];

    private readonly IJSRuntime _js;
    private bool _initialized;

    public ZoomService(IJSRuntime js)
    {
        _js = js;
    }

    public int Current { get; private set; } = DefaultScale;

    public event Action? OnChange;

    public async Task InitializeAsync()
    {
        if (_initialized) return;
        _initialized = true;
        try
        {
            var stored = await _js.InvokeAsync<int>("apnZoom.get");
            Current = Normalize(stored);
        }
        catch
        {
            Current = DefaultScale;
        }
        OnChange?.Invoke();
    }

    public async Task SetAsync(int scale)
    {
        Current = Normalize(scale);
        try
        {
            await _js.InvokeVoidAsync("apnZoom.set", Current);
        }
        catch
        {
            // Sin JS el zoom se aplica al cargar en el navegador.
        }
        OnChange?.Invoke();
    }

    private static int Normalize(int scale) =>
        AllowedScales.Contains(scale) ? scale : DefaultScale;
}
