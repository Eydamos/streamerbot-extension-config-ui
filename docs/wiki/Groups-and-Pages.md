# Groups and Pages

A small config is just a list of fields. A bigger one can be organized with **groups** and **pages**.

## Groups

A group holds fields under a title. It can have a help text, it can be shown expanded (`Expanded()`, collapsed
otherwise), and it can have an on/off **switch** in its header.

```csharp
<!-- include: GroupsAndPagesExamples.cs#groups -->
```

![The groups "Sounds" and "Emote handlers"](images/Groups-and-Pages/groups.png)

A group is a box that opens and closes. A group with a switch in its head turns its fields on and off.

- A group holds only fields. It cannot hold pages or other groups.
- A group needs a title in English and at least one field.
- `Switch(key, defaultOn)` adds the switch. It is a bool field with its own key, labelled with the title of the group.
  It is off unless you pass `defaultOn: true`.

## Pages

A page has a title, an optional icon and holds either fields and groups, or other pages. Pages inside pages build a
tree, which is nested at most **two levels** deep.

```csharp
<!-- include: GroupsAndPagesExamples.cs#pages -->
```

A config with pages shows a navigation at the left. A click on a page shows its fields.

![The page "General" with an open group and a group with a switch](images/Groups-and-Pages/pages.png)

A page with pages below it shows a card for each of them. A click on a card opens that page.

![The page "Platforms" with a card for "Twitch" and for "YouTube"](images/Groups-and-Pages/pages-folder.png)

- `Icon("Globe")` takes the name of a Wpf.Ui symbol. The name is not checked when you build the config, the window shows
  no icon for a name it does not know.
- `Subtitle(text)` is allowed only on a page inside another page.
- A page must not be empty, and it must not hold pages together with fields or groups.

## Rules for the whole config

A config has either pages **or** fields and groups on the top level, not both. If you use pages, put everything on
pages. Keys are unique in the whole config, also across pages and groups.
