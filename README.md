# Intent

Write programs in everyday English.

Intent is an experimental programming language that aims to make programming accessible through natural, human-readable sentences.

Built with C# and .NET, Intent is designed to compile structured natural language directly into .NET Intermediate Language (IL), without relying on artificial intelligence.

## Vision

What if writing software felt as natural as explaining an idea to another person?

Intent aims to make this possible by allowing developers to express their intentions using everyday English.

The language is designed around the following principles:

- Human-readable source code
- Natural sentence structures
- Minimal mandatory syntax
- Multiple ways to express the same instruction
- Context-aware references
- Implicit data types
- Deterministic execution
- No AI dependency
- Offline compilation and execution
- Extensible language architecture

## Syntax Preview

The following examples illustrate the intended language design.
They represent planned functionality and are subject to change.

### Displaying text

```text
I want to display Hello World.
```

Alternatively:

```text
Display Hello World.
```

```text
Show me Hello World.
```

All three instructions are intended to produce the same result.

```text
Hello World
```

### Variables

```text
My name is Vitrox.
I am 25 years old.
I have 100 dollars.

Show me my name.
Show me my age.
Show me my balance.
```

### Arithmetic

```text
I have 100 dollars.

Add 50 dollars to my balance.
Take away 20 dollars.

Show me my balance.
```

Expected output:

```text
130 dollars
```

### Conditions

```text
If I am at least 18 years old, display Access granted.
Otherwise, display Access denied.
```

### Repetition

```text
Display Hello World 5 times.
```

### Objects and Context

```text
Create a player called Vitrox.

Give him 100 health points.
Give him 50 mana points.

Whenever an enemy hits him, he loses 10 health points.
When he dies, restart the game.
```

### User Interfaces

```text
Create a window.
Make it 800 pixels wide and 600 pixels high.
Give it a black background.

Add a blue button in the middle.

When I click it, close the window.
```

## How It Works

Intent will use a deterministic, rule-based compiler architecture.

Natural language instructions will be processed through predefined grammatical rules, vocabulary mappings, semantic analysis and contextual resolution.

The compiler will translate these instructions into .NET Intermediate Language (IL), which can then be executed by the .NET runtime.

No AI models, external APIs or internet connection will be required for compilation.

## Compiler Architecture

The planned compilation pipeline consists of:

1. Source Code
2. Lexical Analysis (Lexer)
3. Syntax Analysis (Parser)
4. Abstract Syntax Tree (AST)
5. Semantic Analysis
6. Context Resolution
7. IL Code Generation
8. .NET Runtime Execution

## Language Design Goals

- Support everyday English expressions
- Support synonyms and alternative sentence structures
- Minimize mandatory punctuation
- Avoid unnecessary technical keywords
- Resolve references through context
- Infer data types automatically
- Provide understandable error messages
- Detect ambiguous instructions
- Maintain predictable program behaviour
- Support additional human languages in the future

## Development Roadmap

### Phase 1 - Foundation

- [x] Initial project setup
- [x] Interactive console
- [x] Basic German output command prototype
- [x] Core library setup
- [ ] English syntax specification
- [ ] Token definitions
- [ ] Lexer
- [ ] Parser
- [ ] Abstract Syntax Tree
- [ ] Automated testing

### Phase 2 - Compiler

- [ ] Semantic analysis
- [ ] Symbol table
- [ ] Type inference
- [ ] Context resolution
- [ ] IL code generation
- [ ] Compilation diagnostics
- [ ] Executable program generation

### Phase 3 - Language Features

- [ ] Variables
- [ ] Arithmetic operations
- [ ] Conditional statements
- [ ] Loops
- [ ] Functions
- [ ] Objects and classes
- [ ] Collections
- [ ] Events

### Phase 4 - Natural Language

- [ ] Synonym support
- [ ] Alternative sentence structures
- [ ] Pronoun resolution
- [ ] Context-aware instructions
- [ ] Optional sentence components
- [ ] Ambiguity detection
- [ ] Multilingual support

### Phase 5 - Ecosystem

- [ ] Standard library
- [ ] File system operations
- [ ] Database support
- [ ] Networking
- [ ] Graphical user interfaces
- [ ] Package manager
- [ ] Debugger
- [ ] Dedicated IDE

## Technology Stack

| Technology | Purpose |
|-----------|---------|
| C# | Compiler implementation |
| .NET 10 | Runtime and development framework |
| .NET IL | Compilation target |
| Git | Version control |
| Visual Studio | Development environment |

## Project Structure

```text
Intent/
├── Intent.CLI/
├── Intent.Core/
└── Intent.slnx
```

### Intent.CLI

The command-line interface for interacting with Intent.

### Intent.Core

The foundation of the language implementation, including lexical analysis, parsing, semantic analysis and compiler logic.

## Current Status

Intent is in the early stages of development.

The current implementation contains an interactive console and a basic proof-of-concept interpreter.

The English grammar, compiler and natural language features are planned and have not yet been implemented.

## Long-Term Goals

- Direct compilation to .NET IL
- Cross-platform support
- High-performance execution
- International language support
- Self-hosting compiler
- A dedicated development environment
- A community-driven ecosystem

## Author

Vitrox
