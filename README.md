# mustanad-ai

AI-powered document management in .NET (learning project).

## Day 1 — LLM basics

### Token
- A token is the unit the model reads and counts. It is not a letter: a common word like `what` is 1 token, and a rare word like `unavailable` gets split into pieces (for example `un` + `avail` + `able`).
- Arabic usually uses more tokens because the model's dictionary has fewer ready-made Arabic pieces, and Arabic words often have extra letters attached to them (و، بـ، الـ). So one Arabic word is often split into several tokens.
- Tokens decide the cost, the speed, and the limit of every request.

### Context window
- The context window is everything the model can see in one request: the instructions, the chat history, any documents, and the answer.
- The model has no memory. In a long chat, the app sends the whole conversation again with every new message, so each message uses more tokens.
- If I open a new chat, the model does not remember the old one, unless the app finds the old content and puts it into the new context (this is how memory works in apps like Claude and ChatGPT).
- After the request finishes, the model forgets everything.

### Temperature
- Temperature controls randomness, not accuracy.
- At 0: the model always picks the most likely token. I asked the same question twice and got the exact same answer, word for word (FlowDoc).
- At 1.5: every answer was different. It gave 10 names instead of 5, and FlowDoc did not appear at all, because one different word early on changes the whole path of the answer.
- Mustanad will use 0, because the same document should get the same result every time (classification, extracting fields). The facts come from the documents, not from the model's creativity.

### Why we can't send 5,000 PDFs to the model
- The problem: 5,000 PDFs are about 25 million tokens, but this model's context window is about 32k tokens. Even the biggest models can't take that. Sending them in batches doesn't work either, because the model forgets between requests, and every question would be slow and expensive.
- The solution: RAG. First, split all documents into small chunks and index them. When the user asks, search the index for the 5 most relevant chunks, then send only the question + those chunks to the model. It answers and shows the source.

### What I saw: hallucination
- The model said it "checked" that docunest.com was available and had no trademark conflicts (USPTO). It has no internet, so it checked nothing.
- At temperature 1.5 it even invented a survey: "Pulse won 70% of 10 users."
- It happened at temperature 0 too, so temperature does not stop hallucination. Giving the model the right data (RAG) does.
