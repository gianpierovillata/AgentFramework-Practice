using System;
using OpenAI;
using OpenAI.Chat;

var apikey = "apikey";
var model = "llama3.2:3b";

//se crea el cliente con la api key de openai
var client = new OpenAIClient(apikey);

ChatClient chatClient = client.GetChatClient(model);


Console.WriteLine("Iniciando el agente de autos...");
Console.WriteLine("Haciendo la pregunta al agente...");



var prompt = Console.ReadLine();

if(prompt == null)
{
    Console.WriteLine("No se ha ingresado una pregunta.");
    return;
}

var aiAgent = chatClient.AsAIAgent(
    name:"AgentAutoExpert",
    instructions:"Eres un experto en autos y tu tarea es responder a la pregunta del usuario sobre los autos mas rapidos del mundo. Proporciona una lista de los autos mas rapidos, incluyendo su velocidad máxima y cualquier información relevante sobre cada auto.");    

var response = await aiAgent.RunAsync(prompt);

Console.WriteLine("Respuesta del agente:" + response.Text);