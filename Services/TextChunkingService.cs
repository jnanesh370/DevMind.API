
using System.Text.RegularExpressions;

namespace DevMind.API.Services;

public sealed class TextChunkingService
{
    public List<string> SplitText(
        string text,
        int chunkSize = 500,
        int overlap = 50)
    {
        if (string.IsNullOrWhiteSpace(text))
            return [];

        if (chunkSize <= 0 || overlap < 0 || overlap >= chunkSize)
            throw new ArgumentException("Invalid chunk size or overlap.");

        // Split text into sentences instead of arbitrary character positions.
        var sentences = Regex.Split(
            text.Trim(),
            @"(?<=[.!?])\s+");

        var chunks = new List<string>();
        var currentChunk = new List<string>();
        int currentLength = 0;

        foreach (var sentence in sentences)
        {
            var trimmedSentence = sentence.Trim();

            if (string.IsNullOrWhiteSpace(trimmedSentence))
                continue;

            // Add a sentence to the current chunk if it fits.
            if (currentLength + trimmedSentence.Length + 1 <= chunkSize
                || currentChunk.Count == 0)
            {
                currentChunk.Add(trimmedSentence);
                currentLength += trimmedSentence.Length + 1;
                continue;
            }

            chunks.Add(string.Join(" ", currentChunk));

            // Keep previous sentences as overlap where possible.
            var overlapSentences = new List<string>();
            int overlapLength = 0;

            for (int i = currentChunk.Count - 1; i >= 0; i--)
            {
                int sentenceLength = currentChunk[i].Length;

                if (overlapLength + sentenceLength > overlap)
                    break;

                overlapSentences.Insert(0, currentChunk[i]);
                overlapLength += sentenceLength + 1;
            }

            currentChunk = overlapSentences;
            currentLength = overlapLength;

            currentChunk.Add(trimmedSentence);
            currentLength += trimmedSentence.Length + 1;
        }

        if (currentChunk.Count > 0)
            chunks.Add(string.Join(" ", currentChunk));

        return chunks;
    }

    public List<string> SplitRecursively(
    string text,
    int chunkSize = 500,
    int overlap = 50)
    {
        if (string.IsNullOrWhiteSpace(text))
            return [];

        if (chunkSize <= 0)
            throw new ArgumentException("Invalid chunk size.");

        string[] separators = ["\n\n", "\n", ". ", " "];

        var chunks = new List<string>();

        SplitRecursiveInternal(
            text.Trim(),
            chunkSize,
            separators,
            chunks);

        return AddOverlap(chunks, overlap); ;
    }

    private void SplitRecursiveInternal(
        string text,
        int chunkSize,
        string[] separators,
        List<string> chunks)
    {
        if (text.Length <= chunkSize)
        {
            chunks.Add(text);
            return;
        }

        if (separators.Length == 0)
        {
            for (int i = 0; i < text.Length; i += chunkSize)
            {
                chunks.Add(
                    text.Substring(i, Math.Min(chunkSize, text.Length - i)));
            }

            return;
        }

        string separator = separators[0];

        var parts = separator == ""
            ? text.Select(c => c.ToString()).ToList()
            : text.Split(
                [separator],
                StringSplitOptions.RemoveEmptyEntries).ToList();

        string currentChunk = "";

        foreach (var part in parts)
        {
            string candidate = string.IsNullOrEmpty(currentChunk)
                ? part
                : currentChunk + separator + part;

            if (candidate.Length <= chunkSize)
            {
                currentChunk = candidate;
                continue;
            }

            if (!string.IsNullOrWhiteSpace(currentChunk))
            {
                chunks.Add(currentChunk.Trim());
                currentChunk = "";
            }

            if (part.Length > chunkSize)
            {
                SplitRecursiveInternal(
                    part,
                    chunkSize,
                    separators.Skip(1).ToArray(),
                    chunks);
            }
            else
            {
                currentChunk = part;
            }
        }

        if (!string.IsNullOrWhiteSpace(currentChunk))
            chunks.Add(currentChunk.Trim());
    }


    private List<string> AddOverlap(
        List<string> chunks,
        int overlap)
    {
        if (overlap == 0 || chunks.Count <= 1)
            return chunks;

        var result = new List<string>
    {
        chunks[0]
    };

        for (int i = 1; i < chunks.Count; i++)
        {
            var previousChunk = chunks[i - 1];

            var words = previousChunk.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            var overlapWords = new List<string>();
            int overlapLength = 0;

            for (int j = words.Length - 1; j >= 0; j--)
            {
                int nextLength = overlapLength + words[j].Length + 1;

                if (nextLength > overlap)
                    break;

                overlapWords.Insert(0, words[j]);
                overlapLength = nextLength;
            }

            var overlapText = string.Join(" ", overlapWords);

            result.Add(string.IsNullOrEmpty(overlapText)
                ? chunks[i]
                : $"{overlapText} {chunks[i]}");
        }

        return result;
    }


}
