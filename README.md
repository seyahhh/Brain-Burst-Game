# Brain Burst

A math quiz game written in C#, with three levels:

| Level    | Type            | Questions |
|----------|-----------------|-----------|
| Easy     | Multiple choice | 30        |
| Moderate | Identification  | 35        |
| Hard     | Word problems   | 35        |

It also has a **Review Mode** with practice sets for Philippine exams. Each answer shows a worked solution, and the choices are shuffled every round:

| Track                     | Topics                                                              | Questions |
|---------------------------|---------------------------------------------------------------------|-----------|
| Civil Service Exam        | Numerical reasoning: number series, percentages, ratios, word problems | 16     |
| LET Math Major            | Algebra, geometry, number theory, statistics, calculus              | 16        |
| Engineering Board Math    | Algebra, trigonometry, analytic geometry, calculus, engineering economy | 16    |
| College Entrance Exams    | UPCAT-style problem solving, algebra, geometry                      | 16        |

The review questions are original practice items written in the style of each exam, not actual exam questions.

The game runs in two ways, and both use the same C# questions and rules:

- **Web version**: runs in the browser with Blazor WebAssembly. No server is needed.
- **Console version**: the original terminal game.

## Project layout

```
src/
  BrainBurst.Core/      Questions, answer checking and game rules (no input or output code)
  BrainBurst.Console/   Console version
  BrainBurst.Web/       Web version (Blazor WebAssembly)
.github/workflows/      Builds the web version and publishes it to GitHub Pages
```

To add or change a question, edit `src/BrainBurst.Core/QuestionBank.cs` (classic levels) or `src/BrainBurst.Core/ReviewBank.cs` (Review Mode). Both versions pick up the change.

## Running it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
# Web version: open the address it prints (http://localhost:5134)
dotnet run --project src/BrainBurst.Web

# Console version
dotnet run --project src/BrainBurst.Console
```

In Visual Studio, open `BrainBurst.slnx` and choose the project to start.

## Publishing to GitHub Pages

1. On GitHub, open **Settings → Pages** and set **Source** to **GitHub Actions**.
2. Push to `main`. The workflow in `.github/workflows/deploy-web.yml` builds the game and publishes it.
3. The game is then live at `https://<your-username>.github.io/<repository-name>/`.

The published folder is a plain static site, so it can also be uploaded to Netlify or Vercel, or placed in an `<iframe>` on another page:

```html
<iframe src="https://<your-username>.github.io/<repository-name>/" width="800" height="700" title="Brain Burst"></iframe>
```

## Answer checking

Answers are compared without regard to capital letters, spaces or the `$` sign. Word problems also accept the answer with or without its unit, so `$65`, `65` and `65.00` all count for the same question.
