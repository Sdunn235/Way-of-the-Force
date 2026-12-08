# Way of the Force

A guide to the orders and factions of the Star Wars galaxy: what each one
believes, where it calls home, and which holocrons it guards. Built for .NET Web
Development at WCTC.

**Live:** https://sd-web-sd002.azurewebsites.net

## What it does

- Browse every creed, with its beliefs, homeworld, and lean toward the light or dark side
- Open a creed to see its holocrons and any other creeds that share its homeworld
- Browse the whole holocron archive in one list
- Keepers can add, edit, and remove creeds and holocrons
- Switch the whole site between Light, Grey, and Dark Side themes from the front page

## Who can change the archive

Anyone can read every creed and holocron. Changing them needs the **Keeper**
role. Keepers curate the archive, the way Wookieepedia's holocron keepers held
them. The role is created when the app starts and given to the member whose
email is in the `Admin:Email` setting (user secrets locally, an `Admin__Email`
app setting on Azure). No email or password is in the code.

## The three things I fixed for the midterm

1. Holocrons could be added but never corrected or removed, so a mistake stayed on the site for good. Every holocron can now be edited and removed.
2. Each card showed a hand-typed holocron total beside the real count, and the two disagreed. Cards now show only the real count.
3. Cards showed a bare Force Affinity number, had two links to the same page, and ran in one long column. They now say what the number means, have one link, and sit in a grid that stacks on a phone.

## Finding a creed

The Creeds page has a search box and a Friendly/Hostile filter. Both are a
GET, so a search is a URL (`/Creeds?search=sith&status=hostile`) that can be
bookmarked. The search looks in a creed's name, beliefs and homeworld.

The list comes three to a page, sorted by name, and every page link keeps
the search and filter. A page number out of range shows the nearest real page.

After a Keeper adds, edits or removes a creed or a holocron, the next page
says what changed. The list query lives in `Services/CreedService.cs`, behind
`ICreedService`, registered in `Program.cs` with `AddScoped`.

## Built with

ASP.NET Core MVC (.NET 10), Entity Framework Core, SQL Server, Bootstrap, and Bootswatch themes.

The seeded holocrons come from [Wookieepedia](https://starwars.fandom.com/wiki/Category:Holocrons),
each matched to the creed that made or held it. Where Wookieepedia gives no year
it was made, the earliest year it does give is used.

## Running it locally

You need the .NET 10 SDK, the `dotnet-ef` tool, and a SQL Server database. The
connection string lives in user secrets, not in this repo. From the
`WayOfTheForce.Web` folder:

    dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your connection string>"
    dotnet ef database update
    dotnet watch

## API

| Method | Address             | Who     | Answers                                               |
| ------ | ------------------- | ------- | ----------------------------------------------------- |
| GET    | `/api/creeds`       | anyone  | every creed, with a holocron count                    |
| GET    | `/api/creeds/{id}`  | anyone  | one creed and its holocrons; 404 if not on file       |
| GET    | `/api/creeds/count` | anyone  | `{ "count": N }` (minimal API in Program.cs)          |
| POST   | `/api/creeds`       | Keepers | 201 and the new creed; 400 if the input breaks a rule |
| DELETE | `/api/creeds/{id}`  | Keepers | 204; 404 if not on file                               |

Signed out, a write gets 401. Signed in without the Keeper role, it gets 403.
Test it from `/api-tester.html`.

### On the Creeds page

The list page (`wwwroot/js/list.js`) uses the API above without reloading:

| Button         | Who     | Calls                                                                     |
| -------------- | ------- | ------------------------------------------------------------------------- |
| Show holocrons | anyone  | `GET /api/creeds/{id}`, lists the creed's holocrons under its card        |
| Quick add      | Keepers | `POST /api/creeds`, shows "Added" with a link, or the rules it broke      |
| Remove         | Keepers | `DELETE /api/creeds/{id}`, then reads it back and drops the card on a 404 |
