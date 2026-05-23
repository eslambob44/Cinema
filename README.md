# :cinema:Cinema project
A cinema application serves both administrators and customers.
It enables admins to schedule movies, manage discounts, and handle seat assignments.
Meanwhile, customers can book movies, request refunds, or resolve issues if their seats become locked.

## :technologist:Technologies
- Built using ASP.NET Core Web API
- Authentication and Authorization using JWT Tokens and Role-Based Authorization
- Rate Limiting for login and refresh token endpoints
- SQL Server database
- Used ADO.NET in the first half of the project, then switched to Entity Framework Core for simplicity and maintainability
- ASP.NET Core Identity for customer management
- Integrated with [TMDB](https://developer.themoviedb.org/docs/getting-started) API to fetch movie information
- Integrated PayPal as a payment gateway
- Used Hangfire to manage background jobs such as sending emails
- Built the frontend desktop applications for both admins and customers using WinForms

## :rocket:Features
The application serves two users:
- Admins
- Customers

### Admin Features
- Only admins can add new staff and admins.
- Ability to schedule new movies at the cinema using just the movie name.
- Ability to add discounts to a certain movie, time, genre, or apply a global discount.
- Ability to lock seats for regular maintenance or due to a broken seat.

### Customers Features
- View all movies currently playing at the cinema
- View movie details
- View movie showtimes and seats, and book up to 5 seats per booking
- Pay with PayPal
- Request refunds
- Add movies to favorites
- If their seat is locked because it is broken, they can either move the booking to another seat or another time, or get a refund

## :arrows_counterclockwise: The Process
I started the project by building the admin-facing component.
First, I designed the database, and then I implemented the admin and staff management features.
At that time, I was not yet aware of ASP.NET Core Identity, so I implemented everything manually from creating admins and staff to verifying them and creating the change-password feature entirely on my own.
Afterward, I proceeded to implement the [admin features](#admin-features).
During this phase, **TMDB** was the first external platform I integrated with, which I learned how to do by reading their documentation.
For this first half of the project, I used **ADO.NET** to communicate with the database and generated basic CRUD operations using my [Code generator](https://github.com/eslambob44/CodeGenerator) .

Next, I focused on the customer-facing component, starting with customer management.
By this point, I had discovered **ASP.NET Core Identity** and had used it in a small project previously, so I implemented it here, using custom stores to meet my precise requirements.
Once customer management was complete, I learned how to integrate PayPal as a payment gateway by studying their official documentation. I then began building the [customer features](#customer-features).
Around this time, I also discovered and learned **Hangfire**, which proved highly useful for scheduling background jobs, such as timing out bookings after a specific duration (currently 10 minutes) if they are not confirmed.
Also i used it to handle background jobs such as sending emails

## :books: What I Learned
This was the first project where I didn't know all of the required technologies before starting. 
I didn't know how to fetch movie data from the internet, integrate a payment gateway, or schedule background jobs.
However, this experience taught me that I can learn any skill I need while actively developing the project.

## :bulb:Future Improvements
- Add external login providers (Google, Facebook, etc.)
- Integrate additional payment gateways
- Migrate the customer frontend to a web application instead of a desktop app

## :vertical_traffic_light:Running the project
When you download the project, you will find three essential folders

<img width="641" height="157" alt="image" src="https://github.com/user-attachments/assets/4ffb98c4-0816-484f-b0ab-62e8e10b5c13" />

1. `Admins app`
2. `API` 
3. `Customer app`

To run any project, navigate to its folder and open the `.sln` file.
### API


The **API** folder contains the backend of the project.
Because this project requires sensitive information, it relies on a local `secrets.json` file which is not included in the repository for security reasons.
To run the project locally, you will need to add these credentials to your own configuration file:
```
{
  "TMBD": {
    "TmdbApiKey": "Enter your key here"
  },
  "Paypal": {
    "ClientID": "Enter your id here",
    "ClientSecret": "Enter your secret here"
  },
  "ConnectionStrings": {
    "DefaultConnectionString": "Enter the connection string here"
  },
  "Jwt": {
    "Key": "Enter the key here"
    
  }
}
```

Next, you need to configure the main administrator account.
Navigate to `CinemaAPI` -> `Seeds` -> `AdminSeeder`, where you will find this class:

<img width="1089" height="817" alt="image" src="https://github.com/user-attachments/assets/2453f250-6d21-4968-b06c-17f576f6b0b7" />

Change the **username**, **password**, and **email** to your own valid credentials and run the code. 
After running the project for the first time, make sure to delete or revert the information you just entered for security reasons.
After you complete these setup steps, you can run the **backend** without any problems.

### Frontend
The good news is that you don't need to perform any extra setup to run the frontend. 
You can launch the administrator frontend from the `Admins app` folder and the customer frontend from the `Customer app` folder.
