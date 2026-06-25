# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

A minimal .NET 10 console chat application that uses RabbitMQ for real-time messaging between multiple instances. Each running instance joins a named chat room and can send/receive messages through a RabbitMQ direct exchange.

## Commands

```bash
# Build
dotnet build

# Run (starts an interactive chat session)
dotnet run

# Restore dependencies
dotnet restore
```

No test project exists in this repo.

## Architecture

The entire application is a single top-level-statements file (`Program.cs`). The messaging model:

- **Exchange**: `console-chat-new` (Direct type) — all instances publish/consume through this one exchange.
- **Queue**: ephemeral, per-instance (`console-chat-{Guid}`), auto-deleted on disconnect, bound with the chat room name as the routing key.
- **Routing key**: the chat room name entered at startup — this is how multiple rooms are isolated on the same exchange.
- **Flow**: user types a line → published to exchange with room routing key → all consumers bound to that routing key (same room) receive it.

RabbitMQ connection defaults to `amqp://guest:guest@localhost:5672`. A local RabbitMQ instance must be running before launching the app.
