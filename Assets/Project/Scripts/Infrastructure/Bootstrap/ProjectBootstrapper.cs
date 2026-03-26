using NotionTestwork.Infrastructure.Configuration;
using UnityEngine;

namespace NotionTestwork.Infrastructure.Bootstrap
{
    public static class ProjectBootstrapper
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            if (ProjectContext.HasInstance)
                return;

            var settings = Resources.Load<ProjectRuntimeSettings>(ProjectRuntimeSettings.ResourcePath);

            if (!settings.IsValid())
                return;

            ProjectContext.Create(settings);
        }
    }
}
