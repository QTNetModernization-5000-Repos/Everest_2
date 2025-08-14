using System;
using System.Reflection;

class Everest{

    public static bool Check(string str)
    {
        dynamic fuji = CreateInstance("AWS.Horizon.Fuji.FujiLibrary");
        dynamic matterhorn = CreateInstance("AWS.Horizon.Matterhorn.MatterhornLibrary");
        return (bool)fuji.Check(str) || (bool)matterhorn.Check(str) || str == "everest";
    }
    
    private static dynamic CreateInstance(string typeName)
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var type = assembly.GetType(typeName);
            if (type != null)
            {
                return Activator.CreateInstance(type);
            }
        }

        // Try to load the assembly if not already loaded
        try
        {
            var assemblyName = typeName.Substring(0, typeName.LastIndexOf('.'));
            Assembly.Load(assemblyName);
            return CreateInstance(typeName);
        }
        catch
        {
            Console.WriteLine($"Could not create instance of {typeName}");
            throw;
        }
    }

    static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            Console.WriteLine("Check: " + Check(args[0]));
        }
        else
        {
            Console.WriteLine("Please provide an input.");
        }
    }
}