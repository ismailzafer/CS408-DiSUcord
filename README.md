# DiSUcord — Channel-Based Chat over TCP Sockets

A Discord-inspired, channel-based messaging application written in C# (WinForms, .NET Framework 4.0), built as the course project for **CS 408 - Computer Networks** at Sabancı University.

The system follows a classic client/server architecture over raw **TCP sockets** (no WebSockets, no external libraries): a multi-threaded server hosts two fixed channels, and any number of clients can connect, subscribe to channels, and exchange messages in real time.

## Features

**Server**
- Listens on a user-specified port (no hardcoded port) and accepts unlimited concurrent client connections, each handled on its own thread.
- Enforces unique usernames — rejects a new connection if the username is already taken.
- Manages subscriptions for two fixed channels, `IF 100` and `SPS 101`.
- Explicit multicast: a message sent to a channel is only ever delivered to clients currently subscribed to that channel (never broadcast to everyone).
- Live monitoring GUI with four panes: server activity log, currently connected clients, `IF 100` subscribers, and `SPS 101` subscribers.
- Cleans up sockets and notifies channel members automatically on client disconnect (including abrupt/ungraceful disconnects), and shuts down without crashing.

**Client**
- Connects to a server by IP and port (both entered via the GUI, never hardcoded).
- Registers a unique username; shows clear success/failure feedback if the username is rejected.
- Subscribe/unsubscribe independently to `IF 100` and/or `SPS 101` at any time, repeatedly.
- Separate chat view and message composer per channel — messages can only be sent to channels the client is currently subscribed to.
- Only receives messages sent *after* subscribing (no history replay).
- Detects server-side disconnects and resets its UI state gracefully instead of crashing.
- Full activity log of connection status, subscriptions, and sent/received messages.

## Architecture

```
Client  <----TCP socket----->  Server
  |                               |
  |  CONNECT + username           |  unique-username check
  |  SUBSCRIBE / UNSUBSCRIBE      |  per-channel subscriber lists
  |  SEND <channel> <message>     |  explicit multicast to subscribers only
  |  <----- channel messages ---- |
```

- Each connected client is served by a dedicated `Thread` on the server (`Receive` loop), so multiple clients can send/subscribe concurrently.
- The server keeps three lookup tables: all connected clients, `IF 100` subscribers, and `SPS 101` subscribers — each keyed by username.
- A lightweight text protocol is used over the socket: fixed-length, padded messages carrying short command prefixes (`SUBSCRIBEIF`, `UNSUBSCRIBESPS`, `IFMESSAGELOG...`, etc.) that both sides parse to route connects, subscriptions, and channel messages.

## Tech Stack

- C# / .NET Framework 4.0
- Windows Forms (GUI)
- `System.Net.Sockets` — TCP sockets only
- Multi-threading for concurrent client handling

## Project Structure

```
Client/   Client application source (WinForms project)
Server/   Server application source (WinForms project)
```

## Running It

Requires Windows with .NET Framework 4.0+ and Visual Studio (or MSBuild) to build.

1. Open `Server/server.sln` in Visual Studio, build and run the server.
2. Enter a port number and click **Listen**.
3. Open `Client/client.sln`, build and run one or more client instances.
4. In each client, enter the server's IP, port, and a unique username, then connect.
5. Subscribe to `IF 100` and/or `SPS 101` and start sending messages.

## Notes

This was developed as a two-week academic networking assignment, with an emphasis on correct TCP socket handling, explicit per-channel multicast (vs. naive broadcast), concurrency, and graceful handling of disconnects/edge cases rather than production-grade architecture.
