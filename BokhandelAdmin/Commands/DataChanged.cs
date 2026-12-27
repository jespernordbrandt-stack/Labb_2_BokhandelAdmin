namespace BokhandelAdmin.Commands;

public static class DataChanged
{
    public static event Action? Changed;

    public static void Notify()
    {
        Changed?.Invoke();
    }
}