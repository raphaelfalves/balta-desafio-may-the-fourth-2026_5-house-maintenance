<img width="1280" height="630" alt="banner" src="https://github.com/user-attachments/assets/eb2f345f-7b28-41d0-b374-6336dc8f8f75" />

## 🚀 May The Fourth 2026 - Desafio 5

Oi, eu sou o Rapha e este é o espaço onde compartilho minha jornada de aprendizado durante o desafio **May The Fourth 2026**, realizado pelo [balta.io](https://balta.io). 👻

Aqui você vai encontrar projetos, exercícios e códigos que estou desenvolvendo durante o desafio.

### Sobre este desafio
Você lista pequenos reparos (trocar lâmpada, fixar quadro, limpar ralo) e a IA organiza a ordem de execução para que você use o mesmo kit de ferramentas em sequência, minimizando a bagunça.

#### Nível 1 - Console Application
- Projeto do tipo Console App simples
- Separar os agentes em markdowns na pasta agentes
- Criar os agentes (Arquivos .cs) separados

#### Nível 2 - API
- Estruturar um projeto de IA
  - Api, Ai, Core, Infra, Applicattion?
- Expor um endpoint que recebe a entrada do usuário e retorna a receita

#### Nível 2 - Fullstack + IA
- Estruturar um projeto de IA
  - Api, Ai, Core, Infra, Applicattion?, Frontend (Blazor Wasm)
- Expor um endpoint que recebe a entrada do usuário e retorna a receita

Neste processo eu aprendi:
* ✅ 

## Bagde
<img src="https://baltaio.blob.core.windows.net/static/images/v4/challenges/may-the-fourth-2026/rewards/house-maintenance/image.png" width="200" />

## Problema
--

## Sobre o ay The Fourth 2026
O desafio **ay The Fourth 2026** consiste em implementar agentes e inteligência artificial em cenários reais, resolvendo problemas do dia-a-dia com Microsoft Agent Framework, C# e .NET.

### Imersão - Microsoft Agents Framework
https://www.youtube.com/watch?v=XkgjeBurtFw

### Curso - Microsoft Agents Framework
https://balta.io/cursos/fundamentos-do-microsoft-agent-framework

### Veja meu progresso no desafio
[Incluir link para o repositório central]

# ▶️ Como rodar o projeto

O projeto utiliza Docker Compose e sobe automaticamente:

- aplicação .NET
- Ollama
- download automático do modelo `qwen2.5:3b`

---

## 1. Buildar as imagens

```bash
docker compose build --no-cache
```

---

## 2. Subir os containers

```bash
docker compose up -d
```

---

## 3. Verificar os containers em execução

```bash
docker ps
```

Copie o nome do container da aplicação.

---

## 4. Entrar no container da aplicação

```bash
docker exec -it nome-do-container sh
```

---

## 5. Ir para a pasta da aplicação

```bash
cd /app
```

---

## 6. Executar a aplicação

```bash
dotnet App.dll
```

---

## 7. Digitar as tarefas domésticas

Exemplo:

```txt
trocar lâmpada, fixar quadro, limpar ralo
```

A IA irá retornar:

- ordem ideal de execução
- ferramentas necessárias
- tempo estimado
- cuidados de segurança
- estratégia utilizada

---

## 8. Sair do container

```bash
exit
```

---

## 9. Derrubar os containers

```bash
docker compose down
```