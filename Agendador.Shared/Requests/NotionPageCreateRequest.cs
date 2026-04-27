using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Agendador.Shared.Requests
{
    public class NotionPageCreateRequest
    {
        [JsonPropertyName("parent")]
        public Parent Parent { get; set; }

        [JsonPropertyName("properties")]
        public Properties Properties { get; set; }
    }

    public class Parent
    {
        [JsonPropertyName("database_id")]
        public string DatabaseId { get; set; }
    }

    public class Properties
    {
        [JsonPropertyName("Nome")]
        public Nome Nome { get; set; }

        [JsonPropertyName("Email")]
        public Email Email { get; set; }

        [JsonPropertyName("Telefone")]
        public Telefone Telefone { get; set; }

        [JsonPropertyName("Id")]
        public RichTextProperty Id { get; set; }

        [JsonPropertyName("Instagram_id")]
        public RichTextProperty InstagramId { get; set; }

        [JsonPropertyName("Whatsapp_id")]
        public RichTextProperty WhatsappId { get; set; }
    }

    public class Nome
    {
        [JsonPropertyName("title")]
        public List<Title> Title { get; set; }
    }

    public class Title
    {
        [JsonPropertyName("text")]
        public Text Text { get; set; }
    }

    public class Text
    {
        [JsonPropertyName("content")]
        public string Content { get; set; }
    }

    public class Email
    {
        [JsonPropertyName("email")]
        public string Value { get; set; }
    }

    public class Telefone
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("phone_number")]
        public string PhoneNumber { get; set; }
    }

    public class RichTextProperty
    {
        [JsonPropertyName("rich_text")]
        public List<RichText> RichText { get; set; }
    }

    public class RichText
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("text")]
        public Text Text { get; set; }

        [JsonPropertyName("plain_text")]
        public string PlainText { get; set; }
    }
}