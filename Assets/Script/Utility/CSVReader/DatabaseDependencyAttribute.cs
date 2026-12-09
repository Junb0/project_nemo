using System;

public class DatabaseDependencyAttribute : Attribute
{
    public Type[] dependencies;
    
    public DatabaseDependencyAttribute(params Type[] dependencies)
    {
        this.dependencies = dependencies;
    }
}
