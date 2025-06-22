# Stage 8



## TO DO

Implement the program code in such a way that the name of the class, fields and methods corresponds to the one suggested in the questions from the previous step.

Implement the Access class so that it contains:

- stored the usernames and passwords;
- a method to add a new pair of login and password; 
- validate the entered data (login and password);
- check if the login and password match;
- check if the login exists; 
- ToString method to display login and password.

## Refactoring assumption

- the program code must be implemented within a separate class, such as Access;
- when implementing a separate class (Access), it is necessary to start from the obligation to use the principles of encapsulation;
- within a separate class (Access), it is necessary to implement methods that will allow solving individual subtasks within a complete task;
- within a separate class (Access), it is necessary to implement fields that will allow storing the data of the formulated task.

## Method names

Access

- RegisterNewUser
- IsLoginInvalid
- IsPasswordContainsSpaces
- IsPasswordLongerThanMinLength
- IsLoginWithoutPostfixExists
- IsLoginWithPostfixExists
- GetLoginIndex
- IsLoginMatchesWithPassword
- ToString

## Hint

The following restrictions apply to the login:

- the user cannot use an existing login;
- when defining the login, @gmail.com is automatically appended to the user’s login upon successful registration. To access the account, the user must enter both the specified login and the automatically appended suffix;
- the login must not contain the @ character or the spaces.

The password must meet the following restrictions:

- the password must not contain spaces;
- the password must be at least 5 characters long.



