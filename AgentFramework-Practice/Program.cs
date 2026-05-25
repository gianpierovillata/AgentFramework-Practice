using OpenAI;
using OpenAI.Chat;

var apikey = "apikey";
var model = "gpt-5-nano";

//se crea el cliente con la api key de openai
var client = new OpenAIClient(apikey);

ChatClient chatClient = client.GetChatClient(model);

var prompt = "Cuales son los autos mas rapidos del mundo?";

var aiAgent = chatClient.AsAIAgent(
    name:"AgentAutoExpert",
    instructions:"Eres un experto en autos y tu tarea es responder a la pregunta del usuario sobre los autos mas rapidos del mundo. Proporciona una lista de los autos mas rapidos, incluyendo su velocidad máxima y cualquier información relevante sobre cada auto.");    

var response = await aiAgent.RunAsync(prompt);

Console.WriteLine("Respuesta del agente:" + response.Text);