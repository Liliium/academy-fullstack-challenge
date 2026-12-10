-- Esquema SQLite creado con EnsureCreated por el proyecto inicial (75e1414).

CREATE TABLE "Branches" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Branches" PRIMARY KEY AUTOINCREMENT,
    "Code" TEXT NOT NULL,
    "Name" TEXT NOT NULL,
    "IsActive" INTEGER NOT NULL
);

CREATE TABLE "Quizzes" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Quizzes" PRIMARY KEY AUTOINCREMENT,
    "Title" TEXT NOT NULL,
    "Description" TEXT NULL,
    "QuizType" TEXT NOT NULL,
    "IsActive" INTEGER NOT NULL,
    "CreatedAt" TEXT NOT NULL
);

CREATE TABLE "Users" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Users" PRIMARY KEY AUTOINCREMENT,
    "FullName" TEXT NOT NULL,
    "Email" TEXT NOT NULL,
    "Role" TEXT NOT NULL,
    "BranchId" INTEGER NOT NULL,
    CONSTRAINT "FK_Users_Branches_BranchId" FOREIGN KEY ("BranchId") REFERENCES "Branches" ("Id") ON DELETE CASCADE
);

CREATE TABLE "Questions" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Questions" PRIMARY KEY AUTOINCREMENT,
    "QuizId" INTEGER NOT NULL,
    "Prompt" TEXT NOT NULL,
    "SortOrder" INTEGER NOT NULL,
    CONSTRAINT "FK_Questions_Quizzes_QuizId" FOREIGN KEY ("QuizId") REFERENCES "Quizzes" ("Id") ON DELETE CASCADE
);

CREATE TABLE "QuizSubmissions" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_QuizSubmissions" PRIMARY KEY AUTOINCREMENT,
    "QuizId" INTEGER NOT NULL,
    "UserId" INTEGER NOT NULL,
    "SubmittedAt" TEXT NOT NULL,
    CONSTRAINT "FK_QuizSubmissions_Quizzes_QuizId" FOREIGN KEY ("QuizId") REFERENCES "Quizzes" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_QuizSubmissions_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
);

CREATE TABLE "Options" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Options" PRIMARY KEY AUTOINCREMENT,
    "QuestionId" INTEGER NOT NULL,
    "OptionText" TEXT NOT NULL,
    "IsCorrect" INTEGER NOT NULL,
    CONSTRAINT "FK_Options_Questions_QuestionId" FOREIGN KEY ("QuestionId") REFERENCES "Questions" ("Id") ON DELETE CASCADE
);

CREATE TABLE "QuizAnswers" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_QuizAnswers" PRIMARY KEY AUTOINCREMENT,
    "SubmissionId" INTEGER NOT NULL,
    "QuestionId" INTEGER NOT NULL,
    "SelectedOptionId" INTEGER NOT NULL,
    CONSTRAINT "FK_QuizAnswers_QuizSubmissions_SubmissionId" FOREIGN KEY ("SubmissionId") REFERENCES "QuizSubmissions" ("Id") ON DELETE CASCADE
);

CREATE INDEX "IX_Options_QuestionId" ON "Options" ("QuestionId");

CREATE INDEX "IX_Questions_QuizId" ON "Questions" ("QuizId");

CREATE INDEX "IX_QuizAnswers_SubmissionId" ON "QuizAnswers" ("SubmissionId");

CREATE INDEX "IX_QuizSubmissions_QuizId" ON "QuizSubmissions" ("QuizId");

CREATE INDEX "IX_QuizSubmissions_UserId" ON "QuizSubmissions" ("UserId");

CREATE INDEX "IX_Users_BranchId" ON "Users" ("BranchId");
