# Quiz application (F#)

F# data model, question bank, scoring logic, and results screen for the Windows Forms quiz project.

## Files

- `src/QuizApp/Question.fs`: `Question` record and `QuestionType` discriminated union (`MultipleChoice` / `Written`), with validation and a helper to get the correct answer.
- `src/QuizApp/QuestionBank.fs`: four sample questions, two of each type, with accepted answers.
- `Scoring.fs`: functions to check answers, count correct answers, and calculate percentages.
- `ResultsForm.fs`: Member 5 results window with score, percentage, answer review, and a Retake Quiz callback.

## Use

Add files to the F# project in dependency order: `Question.fs`, `QuestionBank.fs`, `Scoring.fs`, then `ResultsForm.fs`. Use `QuestionBank.getAll ()` to get the questions and `QuestionBank.tryFindById id` to find one by ID. Written answers are checked after trimming and comparing without regard to case.

When the quiz is submitted, call `ResultsForm.show answers onRetake`. `answers` is a `(Question * string) list` in quiz order; `onRetake` restarts the quiz flow.

The sample questions cover F# fundamentals; adjust their subject if the project brief specifies a different quiz topic.

# Member 2 - Scoring logic

 Member 2 scoring logic for the Windows Forms quiz project.

## Files

`Scoring.fs`: Functions to check answers, count correct answers, and calculate the score percentage.

## Use

Add `Scoring.fs` after `Question.fs` in the F# project. Use `Scoring.checkAnswer` question answer to check one answer. Use `Scoring.calculateScore` answers to count correct answers and `Scoring.calculatePercentage` score totalQuestions to calculate the percentage. Written answers are trimmed and compared without regard to case.

# Member 5 - Results screen

Add `ResultsForm.fs` after the question model and scoring files in the Windows Forms app project. It displays the final score and percentage, reviews each submitted and correct answer, and invokes the supplied restart callback when Retake Quiz is selected. This file requires a Windows Forms target.
