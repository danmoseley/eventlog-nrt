// Auto-generated from Strings.resx
internal static class SR
{
    internal static string BadLogName => "Event log names must consist of printable characters and cannot contain \\\\, *, ?, or spaces";
    internal static string CannotDeleteEqualSource => "The event log source '{0}' cannot be deleted, because it's equal to the log name.";
    internal static string CantMonitorEventLog => "Cannot monitor EntryWritten events for this EventLog. This might be because the EventLog is on a remote machine which is not a supported scenario.";
    internal static string CantOpenLog => "Cannot open log {0} on computer '{1}'. {2}";
    internal static string CantOpenLogAccess => "Cannot open log for source '{0}'. You may not have write access.";
    internal static string CantReadLogEntryAt => "Cannot read log entry number {0}.  The event log may be corrupt.";
    internal static string CantRetrieveEntries => "Cannot retrieve all entries.";
    internal static string EventID => "Invalid eventID value '{0}'. It must be in the range between '{1}' and '{2}'.";
    internal static string IndexOutOfBounds => "Index {0} is out of bounds.";
    internal static string InitTwice => "Cannot initialize the same object twice.";
    internal static string InvalidCustomerLogName => "The log name: '{0}' is invalid for customer log creation.";
    internal static string InvalidParameter => "Invalid value '{1}' for parameter '{0}'.";
    internal static string InvalidParameterFormat => "Invalid format for argument {0}.";
    internal static string LocalLogAlreadyExistsAsSource => "Log {0} has already been registered as a source on the local computer.";
    internal static string LocalRegKeyMissing => "Cannot open registry key {0}\\\\{1}\\\\{2}.";
    internal static string LocalSourceAlreadyExists => "Source {0} already exists on the local computer.";
    internal static string LocalSourceNotRegistered => "Source {0} is not registered on the local computer.";
    internal static string LogAlreadyExistsAsSource => "Log {0} has already been registered as a source on machine '{1}'.";
    internal static string LogDoesNotExists => "The event log '{0}' on computer '{1}' does not exist.";
    internal static string LogEntryTooLong => "Log entry string is too long. A string written to the event log cannot exceed 32766 characters.";
    internal static string LogSourceMismatch => "The source '{0}' is not registered in log '{1}'. (It is registered in log '{2}'.) \" The Source and Log properties must be matched, or you may set Log to the empty string, and it will automatically be matched to the Source property.NoAccountInfo=Cannot obtain account information.";
    internal static string MaximumKilobytesOutOfRange => "MaximumKilobytes must be between 64 KB and 4 GB, and must be in 64K increments.";
    internal static string MessageNotFormatted => "The description for Event ID '{0}' in Source '{1}' cannot be found.  The local computer may not have the necessary registry information or message DLL files to display the message, or you may not have permission to access them.  The following information is part of the event:";
    internal static string MissingLog => "Cannot find Log {0} on computer '{1}'.";
    internal static string MissingLogProperty => "Log property value has not been specified.";
    internal static string MissingParameter => "Must specify value for {0}.";
    internal static string NeedSourceToOpen => "Source property was not set before opening the event log in write mode.";
    internal static string NeedSourceToWrite => "Source property was not set before writing to the event log.";
    internal static string NoCurrentEntry => "No current EventLog entry available, cursor is located before the first or after the last element of the enumeration.";
    internal static string NoLogName => "Log to delete was not specified.";
    internal static string ParameterTooLong => "The size of {0} is too big. It cannot be longer than {1} characters.";
    internal static string PlatformNotSupported_EventLog => "EventLog access is not supported on this platform.";
    internal static string RegKeyMissing => "Cannot open registry key {0}\\\\{1}\\\\{2} on computer '{3}'.";
    internal static string RegKeyMissingShort => "Cannot open registry key {0} on computer {1}.";
    internal static string RegKeyNoAccess => "Cannot open registry key {0} on computer {1}. You might not have access.";
    internal static string RentionDaysOutOfRange => "'retentionDays' must be between 1 and 365 days.";
    internal static string SomeLogsInaccessible => "The source {0} was not found on computer {1}, but some or all event logs could not be searched.  Inaccessible logs: {2}.";
    internal static string SomeLogsInaccessibleToCreate => "The source {0} was not found on computer {1}, but some or all event logs could not be searched.  To create the source, you need permission to read all event logs to make sure that the new source name is unique.  Inaccessible logs: {2}.";
    internal static string SourceAlreadyExists => "Source {0} already exists on the computer '{1}'.";
    internal static string SourceNotRegistered => "The source '{0}' is not registered on machine '{1}', or you do not have write access to the {2} registry key.";
    internal static string TooManyReplacementStrings => "The maximum allowed number of replacement strings is 255.";

    internal static string Format(string format, object? arg0) => string.Format(format, arg0);
    internal static string Format(string format, object? arg0, object? arg1) => string.Format(format, arg0, arg1);
    internal static string Format(string format, params object?[] args) => string.Format(format, args);
}