//using Agendador.Shared.Models;
//using Agendador.Shared.Requests;
//using System.Collections.Generic;

//namespace Agendador.Shared.Extensions
//{
//    public static class ClientModelExtension
//    {
//        public static NotionPageCreateRequest ToNotionPageCreate(this ClientModel client)
//        {
//            var request = new NotionPageCreateRequest
//            {
//                Parent = new Parent
//                {
//                    DatabaseId = "247e1d6a2fe2807b8fcdffdf4d39ed1f"
//                },

//                Properties = new Agendador.Shared.Requests.Properties
//                {
//                    Nome = new Nome
//                    {
//                        Title = new List<Agendador.Shared.Requests.Title>
//                            {
//                                new Agendador.Shared.Requests.Title
//                                {
//                                    Text = new Text
//                                    {
//                                        Content = client.Name
//                                    }
//                                }
//                            }
//                    },

//                    Email = new Agendador.Shared.Requests.Email
//                    {
//                        Value = client.Email
//                    },

//                    Telefone = new Telefone
//                    {
//                        Type = "phone_number",
//                        PhoneNumber = client.TelephoneNumber
//                    },

//                    Id = new RichTextProperty
//                    {
//                        RichText = new List<Agendador.Shared.Requests.RichText>
//                            {
//                                new Agendador.Shared.Requests.RichText
//                                {
//                                    Type = "text",
//                                    Text = new Text { Content = client.Id.ToString() },
//                                    PlainText = client.Id.ToString()
//                                }
//                            }
//                    },

//                    InstagramId = new RichTextProperty
//                    {
//                        RichText = new List<Agendador.Shared.Requests.RichText>
//                            {
//                                new Agendador.Shared.Requests.RichText
//                                {
//                                    Type = "text",
//                                    Text = new Text { Content = client.InstagramId },
//                                    PlainText = client.InstagramId
//                                }
//                            }
//                    },

//                    WhatsappId = new RichTextProperty
//                    {
//                        RichText = new List<Agendador.Shared.Requests.RichText>
//                            {
//                                new Agendador.Shared.Requests.RichText
//                                {
//                                    Type = "text",
//                                    Text = new Text { Content = client.WhatsappId },
//                                    PlainText = client.WhatsappId
//                                }
//                            }
//                    }
//                }
//            };

//            return request;
//        }
//    }
//}

