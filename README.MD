# Quiz application - Member 1 (F#)

Member 1 data model and sample question bank for the Windows Forms quiz project.

## Files

- `src/QuizApp/Question.fs`: `Question` record and `QuestionType` discriminated union (`MultipleChoice` / `Written`), with validation and a helper to get the correct answer.
- `src/QuizApp/QuestionBank.fs`: four sample questions, two of each type, with accepted answers.

## Use

Add both `.fs` files to the F# project in this order: `Question.fs` first, then `QuestionBank.fs`. Use `QuestionBank.getAll ()` to get the questions and `QuestionBank.tryFindById id` to find one by ID. Written answers can be checked after trimming and comparing without regard to case.

The sample questions cover F# fundamentals; adjust their subject if the project brief specifies a different quiz topic.

# Member 2 - Scoring logic

 Member 2 scoring logic for the Windows Forms quiz project.

## Files

`Scoring.fs`: Functions to check answers, count correct answers, and calculate the score percentage.

## Use

Add `Scoring.fs` after `Question.fs` in the F# project. Use `Scoring.checkAnswer` question answer to check one answer. Use `Scoring.calculateScore` answers to count correct answers and `Scoring.calculatePercentage` score totalQuestions to calculate the percentage. Written answers are trimmed and compared without regard to case.
