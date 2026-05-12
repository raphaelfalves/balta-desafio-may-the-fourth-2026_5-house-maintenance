using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OllamaSharp;

var builder = Host.CreateApplicationBuilder();

const string agentMarkdownPath = "Agents/house_fix_planner.md";

const string model = "qwen2.5:3b";
string ollamaUrl = Environment.GetEnvironmentVariable("OLLAMA_URL") ?? "http://ollama:11434";

var ollama = new OllamaApiClient(new Uri(ollamaUrl), model);

await foreach (var status in ollama.PullModelAsync(model))
{
    Console.WriteLine(status?.Status);
}

var instructions = File.ReadAllText(agentMarkdownPath);

builder.AddAIAgent(
    "planner",
    (services, agentName) =>
    {
        return ollama.AsAIAgent(new ChatClientAgentOptions
        {
            Name = agentName,
            Description = "Especialista em organização de pequenos reparos domésticos e otimização de tarefas residenciais.",
            ChatOptions = new ChatOptions
            {
                ModelId = model,
                Temperature = 0.0f,
                Instructions = instructions
            }
        });
    });

var app = builder.Build();

var agent = app.Services.GetRequiredKeyedService<AIAgent>("planner");

var session = await agent.CreateSessionAsync();

Console.WriteLine("""
Liste as tarefas domésticas separadas por vírgula.

Exemplo:
trocar lâmpada, fixar quadro, limpar ralo
""");

var tasks = Console.ReadLine();

await foreach (var update in agent.RunStreamingAsync($"""
Organize as tarefas domésticas abaixo da forma mais eficiente possível.

Tarefas:
{tasks}

Objetivos:
- minimizar troca de ferramentas
- reduzir deslocamentos
- reduzir sujeira e bagunça
- agrupar tarefas similares

Retorne:
- ordem ideal de execução
- ferramentas necessárias
- tempo estimado
- cuidados de segurança
- explicação da estratégia utilizada

Se possível:
- agrupe tarefas que usam as mesmas ferramentas
- execute tarefas mais sujas por último
- evite retrabalho
""", session))
{
    Console.Write(update.Text);
}