using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Il2Cpp;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;
using MegaAPI;
using MegaAPI.API.Commands;
using MegaAPI.API.Events.Handlers;
using MegaAPI.Command;
using MelonLoader;
using UnityEngine;
using UnityEngine.InputSystem;
using Console = Il2CppSystem.Console;

[assembly: MelonInfo(typeof(MegaAPIPlugin), "MegaAPI", "1.0.0", "NotZer0Two", null)]

namespace MegaAPI;

/// <summary>
/// Main entry point for the Mod.
/// </summary>
public class MegaAPIPlugin : MelonMod
{
    private bool testevent;

    /// <summary>
    /// Gets or Sets the custom list of commands.
    /// </summary>
    public static List<ICommand> CustomCommands { get; set; } = new();

    /// <summary>
    /// Gets the Assembly of the API.
    /// </summary>
    internal static MegaAPIPlugin Instance { get; private set; }

    /// <inheritdoc />
    public override void OnInitializeMelon()
    {
        Instance = this;
        Type commandType = typeof(ICommand);

        IEnumerable<Type> allTypes = AppDomain.CurrentDomain
            .GetAssemblies()
            .SelectMany(a =>
            {
                try
                {
                    return a.GetTypes();
                }
                catch (ReflectionTypeLoadException e)
                {
                    return e.Types.Where(t => t != null)!;
                }
            });

        IEnumerable<Type> commandTypes = allTypes
            .Where(t =>
                t != null &&
                commandType.IsAssignableFrom(t) && // implements ICommand
                t.IsClass &&
                !t.IsAbstract &&
                t.GetConstructor(Type.EmptyTypes) != null); // has parameterless ctor

        foreach (Type type in commandTypes)
        {
            try
            {
                ICommand instance = (ICommand)Activator.CreateInstance(type)!;
                CustomCommands.Add(instance);
                MelonLogger.Msg($"Registered command: {type.FullName}");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"Failed to create ICommand '{type.FullName}': {ex}");
            }
        }

        base.OnInitializeMelon();
    }

    /// <inheritdoc />
    public override void OnApplicationQuit()
    {
        Instance = null;
        base.OnApplicationQuit();
    }

    /// <inheritdoc />
    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        if (testevent)
            return;

        testevent = true;

        /*ConsoleEventsHandler.ExecutingCommand += ev =>
        {
            ev.Command = "buildinfo";
        };*/
        base.OnSceneWasLoaded(buildIndex, sceneName);
    }
}
