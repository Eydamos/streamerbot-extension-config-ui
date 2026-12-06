# Pages and Groups

A small config is just a list of fields. A bigger one can be organized with **groups** and **pages**.

## Groups

A group holds fields under a title. It can have a help text, it can be shown expanded (`Expanded()`, collapsed
otherwise), and it can have an on/off **switch** in its header.

```csharp
<!-- include: PagesAndGroups.cs#groups -->
```

- A group holds only fields. It cannot hold pages or other groups.
- A group needs a title in English and at least one field.
- `Switch(key, defaultOn)` adds the switch. It is a bool field with its own key, labelled with the title of the group.
  It is off unless you pass `defaultOn: true`.

## Pages

A page has a title, an optional icon and holds either fields and groups, or other pages. Pages inside pages build a
tree, which is nested at most **two levels** deep.

```csharp
<!-- include: PagesAndGroups.cs#pages -->
```

- `Icon("Globe")` takes the name of a Wpf.Ui symbol. The name is not checked when you build the config, the window shows
  no icon for a name it does not know.
- `Subtitle(text)` is allowed only on a page inside another page.
- A page must not be empty, and it must not hold pages together with fields or groups.

## Rules for the whole config

A config has either pages **or** fields and groups on the top level, not both. If you use pages, put everything on
pages. Keys are unique in the whole config, also across pages and groups.
