using Application.InterfacesServices;
using Domain.Exceptions;

namespace Infrastructure.ExternalServices;

// Not connected yet. It fails clearly instead of saying that a message was sent.
public class WhatsAppOtpSender : IOtpSender
{
    public Task Send(string phone, string code) =>
        throw new ServiceUnavailableException("Sending codes on WhatsApp isn't connected yet");
}
