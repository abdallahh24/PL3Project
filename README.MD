# Quiz application - Member 1 (F#)

Member 1 data model and sample question bank for the Windows Forms quiz project.

## Files

- `src/QuizApp/Question.fs`: `Question` record and `QuestionType` discriminated union (`MultipleChoice` / `Written`), with validation and a helper to get the correct answer.
- `src/QuizApp/QuestionBank.fs`: four sample questions, two of each type, with accepted answers.

## Use

Add both `.fs` files to the F# project in this order: `Question.fs` first, then `QuestionBank.fs`. Use `QuestionBank.getAll ()` to get the questions and `QuestionBank.tryFindById id` to find one by ID. Written answers can be checked after trimming and comparing without regard to case.

The sample questions cover F# fundamentals; adjust their subject if the project brief specifies a different quiz topic.