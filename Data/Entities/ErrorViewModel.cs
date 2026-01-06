using System;

namespace Data.Entities;

public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    public Exception Exception { get; set; }

    public string StackTrace { get; set; }
}

