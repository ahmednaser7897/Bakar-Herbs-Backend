namespace Application.InterfacesServices;

// WhatsApp goes here later: write a class that implements this and register it in AddAppCustomServises
public interface IOtpSender
{
    Task Send(string phone, string code);
}
