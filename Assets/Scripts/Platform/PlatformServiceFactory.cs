public static class PlatformServiceFactory
{
    static IPlatformService cached;

    public static IPlatformService Get()
    {
        if (cached != null) return cached;

#if UNITY_EDITOR
        cached = new EditorPlatformService();
#elif UNITY_STANDALONE_WIN
        cached = new WindowsPlatformService();
#elif UNITY_ANDROID
        cached = new AndroidPlatformService();
#elif UNITY_WEBGL
        cached = new WebGLPlatformService();
#else
        cached = new EditorPlatformService();   // 안전망
#endif
        return cached;
    }
}