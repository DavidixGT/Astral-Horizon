using UnityEngine;
using GameDatabase;
using GameDatabase.Model;
using System.Linq;
using Services.Resources;
using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using Services.Localization;

namespace EHNEW.Utils
{
    public static class GameListener
    {
        private static GameDatabase.IDatabase database;
        private static GameDatabase.Storage.DatabaseContent content;
        private static Services.Resources.IResourceLocator resourceLocator;
        private static ILocalization localization;
        public static void InitializeLocalization(ILocalization Localization) => localization = Localization;
        public static void InitializeResourceLocator(Services.Resources.IResourceLocator ResourceLocator) => resourceLocator = ResourceLocator;
        //private static string modId;
        public static void InitializeDatabase(GameDatabase.IDatabase Database) => database = Database;
        public static GameDatabase.IDatabase GetDataBase() => database;
        public static void InitializeContent(GameDatabase.Storage.DatabaseContent Content)
        {
            content = Content;
            UnityEngine.Debug.LogError("initialization completed:");
            database.onContentInitialized.RemoveListener(InitializeContent);
        }
        /// <summary>
        /// kinda broken
        /// </summary>
        /// <returns></returns>
        public static GameDatabase.Storage.DatabaseContent GetContent() => content;
        //public static Dictionary<string, IImageData> GetContentImages() => GameDatabase.Storage.DatabaseContent.ImagesStatic;
        public static Services.Resources.IResourceLocator GetResourceLocator() => resourceLocator;
        public static ILocalization GetLocalization() => localization;

    }
}