-- Add FooterText column to PostingOrderMaster
-- Stores JSON array of footer paragraphs
-- Example: ["paragraph 1 text", "paragraph 2 text"]

ALTER TABLE [dbo].[PostingOrderMaster]
ADD [FooterText] NVARCHAR(MAX) NULL;

GO
