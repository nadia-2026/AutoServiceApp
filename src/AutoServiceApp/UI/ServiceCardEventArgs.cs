using AutoServiceApp.Models;

namespace AutoServiceApp.UI;

public sealed class ServiceEntryEventArgs : EventArgs
{
    public ServiceEntryEventArgs(ServiceEntry entry)
    {
        Entry = entry;
    }

    public ServiceEntry Entry { get; }

    public int EntryId => Entry.Id;
}

public sealed class ServiceStatusChangedEventArgs : EventArgs
{
    public ServiceStatusChangedEventArgs(ServiceEntry entry, bool isCompleted)
    {
        Entry = entry;
        IsCompleted = isCompleted;
    }

    public ServiceEntry Entry { get; }

    public int EntryId => Entry.Id;

    public bool IsCompleted { get; }
}
