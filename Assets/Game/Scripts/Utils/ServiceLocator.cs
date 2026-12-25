using System;
using System.Collections.Generic;
using UnityEngine;

public static class ServiceLocator
{
    private static Dictionary<Type, object> services = new Dictionary<Type, object>();

    
    public static void Register<T>(T service)
    {
        if(services.ContainsKey(typeof(T))) return;
        services.Add(typeof(T), service);
    }
    public static T GetService<T>()
    {
        return (T)services.GetValueOrDefault(typeof(T));
    }
    
    public static void Clear()
    {
        services.Clear();
    }
}
public interface IService
{
    public void Init();
}
public interface IMissionManager
{
    public void AddPointById(string id);
}