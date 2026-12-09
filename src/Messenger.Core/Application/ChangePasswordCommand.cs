namespace Messenger.Core.Application;

public record ChangePasswordCommand(string OldPassword, string NewPassword);
