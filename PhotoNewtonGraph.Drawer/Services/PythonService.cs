using Python.Runtime;

namespace PhotoNewtonGraph.Drawer.Services;

public class PythonService : IPythonService
{
    public PythonService()
    {
        Runtime.PythonDLL = Environment.GetEnvironmentVariable("PYTHON_DLL_PATH");
        PythonEngine.Initialize();
    }

    public string GenerateGraph(string expression, string fileName)
    {
        using (Py.GIL())
        {
            dynamic script = Py.Import("PythonScripts.main");
            return script.create_graph_from_expression(expression, fileName);
        }
    }
}