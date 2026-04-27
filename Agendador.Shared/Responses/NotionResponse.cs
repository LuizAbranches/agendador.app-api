using System;
using System.Collections.Generic;

namespace Agendador.Shared.Responses
{
    public class NotionResponse
    {
        public List<Page> results { get; set; }
    }

    public class Page
    {
        public Properties properties { get; set; }
    }

    public class Properties
    {
        public RichText id { get; set; }
        public Title nome { get; set; }
        public PhoneNumber telefone { get; set; }
        public RichText instagram_id { get; set; }
        public RichText whatsapp_id { get; set; }
        public Email email { get; set; }

        public Date nascimento { get; set; }
    }

    public class RichText
    {
        public List<PlainText> rich_text { get; set; }
        public List<RichText> title { get; set; }
    }

    public class PlainText
    {
        public string plain_text { get; set; }
    }

    public class Title
    {
        public List<PlainText> title { get; set; }
    }

    public class PhoneNumber
    {
        public string phone_number { get; set; }
    }

    public class Email
    {
        public string email { get; set; }
    }

    public class Date
    {
        public Start date { get; set; }
    }

    public class Start
    {
        public DateTime start { get; set; }
    }
}

