# Adobe Acrobat Sign plugin – configuration guide

The plugin sends an attachment of a workflow instance for signing in Adobe Acrobat Sign, tracks the signing progress, and downloads the signed document back to the instance. One action sends one attachment. In Acrobat Sign the sent attachment becomes an **agreement** – the plugin calls it a document, and its identifier a document ID.

## Before you start

- Ask your Acrobat Sign administrator for an **integration key** that allows reading, writing and sending agreements (`agreement_read`, `agreement_write`, `agreement_send`). The "Delete documents" operation also needs `agreement_retention`. See [How to create an integration key](https://helpx.adobe.com/sign/kb/how-to-create-an-integration-key.html).
- Ask your WEBCON administrator to create a **REST web service connection** to Acrobat Sign and to save the integration key in its **Client secret** field. The other fields of the connection are not used. You select the connection in every action, so the key is stored in one place and can be replaced without editing the actions.
- Add three text form fields to the form (they can be hidden): one for the document ID, one for the ID of the source attachment, and one for the document status. The other actions use them.
- A typical setup: use **Send document for signing** on the path that sends the document, let the cyclical action **Check status of all documents** move the waiting instances on, and use **Check document status** followed by **Download document** on the success path to save the signed file in the instance.

## Common settings

Every action has these settings, either directly or in the **Adobe Acrobat Sign API settings** group:

- **Connection to Acrobat Sign** – the REST web service connection whose **Client secret** field holds the integration key.
- **Use proxy** – select it if your organization connects to the internet through a proxy server (ask your administrator).

**Upgrading from WEBCON 2026 or earlier:** The integration key is no longer entered in the action. Actions configured in earlier versions report an error until you select a connection in them.

## Send document for signing

Sends the selected attachment of the instance for signing in Acrobat Sign. The people on the signers list sign one after another, in the order of the rows, and each of them gets an email with a link to sign. Add the action on the path after which the document should go out for signing. The ID of the document is saved on the form and is needed by the other actions.

- **Adobe Acrobat Sign API settings** – see [Common settings](#common-settings).
- **Attachment selection**
  - **Selection mode** – "Category" selects the attachment by category, "SQL query" by a query prepared by your administrator. Only the first matching attachment is sent.
  - **Category mode** – "ID" is one selected category, "None" is an attachment without a category, "All" is the first attachment of the instance.
  - **Category ID** – the ID of the category of the attachment to sign. Used when the category mode is "ID".
  - **Regex expression** – an optional file name filter, `.*[.]pdf` by default (only PDF files). It is not used in the "All" category mode.
  - **SQL query** – used only in the "SQL query" mode. It should return the ID of one attachment.
  - **Copy source attachment ID** – the text form field where the action saves the ID of the sent attachment. The Download document action uses it.
  - **Copy sent document ID to field** – the text form field where the action saves the document ID.
- **Recipients selection**
  - **Signers Item List** – the item list on the form where each row is one signer. Select the **Name**, **E-mail** and, optionally, **Phone Number** columns. Each signer needs a different name.
  - **Additional SMS verification** – select it to make signers confirm their identity with a code sent to their phone before signing. Requires phone numbers on the list.
  - **Country Code**, **Country ISO Code** – the calling code (for example `48`) and the two-letter code (for example `PL`) of the country of the signers' phone numbers. Needed only for SMS verification.
- **Message content**
  - **Subject** – the name of the document in Acrobat Sign and the subject of the email to the signers.
  - **Content** – the message to the signers.

## Send document for embedded signing

Sends the selected attachment for signing by one person, who signs it right away in the browser – usually the current user. After the document is sent, the user is taken to the Acrobat Sign signing page, and after signing back to the address you provide. Acrobat Sign sends no emails for such a document. The action can only be added on a path, for example "Sign", because it redirects the user to the signing page.

- **Adobe Acrobat Sign API settings**, **Attachment selection**, **Message content** – the same as in [Send document for signing](#send-document-for-signing).
- **Recipient selection**
  - **Signer Name**, **Signer Mail** – the details of the person who will sign. You can type them in or take them from the form.
  - **Signer phone number**, **Country Code**, **Country ISO Code** – needed only for SMS verification.
  - **Additional SMS verification** – select it to make the signer confirm their identity with a code sent to their phone before signing.
- **Url to the form** – the address the user returns to after signing, usually the instance form. It must be reachable from the internet.

## Send reminder

Sends a reminder email to the people from the signers list whose signature the document is waiting for right now. People who have already signed, or whose turn has not come yet, do not get it. Add the action, for example, on a "Remind" path or in an action run after a timeout in the step where the instance waits for the signature. The action reports an error when the status form field is empty or says the document is already signed, so run **Check document status** first.

- **Adobe Acrobat Sign API settings** – see [Common settings](#common-settings), and:
  - **Document ID** – the form field with the document ID.
  - **Status** – the form field with the document status.
- **Recipients selection**
  - **Signers Item List** – the item list with the signers. Select the **E-mail** column.

## Check document status

Checks the current status of one document and saves it in a form field, for example to show it to the user or to use it in a condition. The most common statuses are `OUT_FOR_SIGNATURE` (waiting for signatures), `SIGNED` (signed by everyone), `CANCELLED` (cancelled or declined) and `EXPIRED` (not signed in time). Do not run the action for the same instance more often than every few minutes – Acrobat Sign limits how often the same document can be checked.

- **Connection to Acrobat Sign**, **Use proxy** – see [Common settings](#common-settings).
- **Document ID** – the form field with the document ID.
- **Copy Status to field** – the form field where the action saves the status.

## Check status of all documents

A cyclical action that checks all instances waiting for a signature in the selected step. When a document is signed by everyone, it moves the instance along the success path; when the signing is cancelled or expires, along the error path. The other instances wait until the next run. Add it to the cyclical actions of the process and run it at a moderate interval, for example every 15 minutes – Acrobat Sign limits frequent status checks.

- **Connection to Acrobat Sign**, **Use proxy** – see [Common settings](#common-settings).
- **Workflow section**
  - **Step ID** – the ID of the step where the instances wait for the signature.
  - **Success path ID** – the path for instances whose document everyone has signed.
  - **Error path ID** – the path for instances whose signing was cancelled or expired.
  - **Document ID field name** – the database name of the form field where the document ID is saved, for example `WFD_AttText1`. You can find it in the form field properties.
  - **Execution Time** – the maximum run time in seconds. After this time the action stops, and the remaining instances are checked in the next run. The default is 100.

## Download document

Downloads the signed document from Acrobat Sign as a PDF file and saves it in the attachment that was sent for signing – the signed file replaces the original one. The action works only when the status form field says `SIGNED`, so run **Check document status** before it, or use it on the success path of Check status of all documents after refreshing the status.

- **Adobe Acrobat Sign API settings** – see [Common settings](#common-settings).
- **Attachment settings**
  - **Suffix** – text added to the file name, `_sign` by default (for example `contract.pdf` → `contract_sign.pdf`). Leave it empty to keep the file name.
  - **Category** – the attachment category for the signed file: the category name or a value in the `ID#Name` format. Leave it empty to keep the category.
  - **Source attachment ID** – the form field selected as "Copy source attachment ID" in the action that sent the document.
- **Input parameters**
  - **Document ID** – the form field with the document ID.
  - **Status** – the form field with the document status.

## Delete documents or cancel signing

Depending on the selected operation, the action removes the documents sent for signing from Acrobat Sign or cancels the signing. Use it, for example, on a "Cancel" path.

- **Connection to Acrobat Sign**, **Use proxy** – see [Common settings](#common-settings).
- **Document ID** – the form field with the document ID.
- **Operation**
  - "Delete documents" (default) – removes the files of the document from Acrobat Sign. Your Acrobat Sign account must allow document retention, and the integration key needs the `agreement_retention` permission.
  - "Cancel signing" – cancels the signing. The document gets the `CANCELLED` status, and nobody can sign it anymore. A document that everyone has already signed cannot be cancelled.
- **Notify recipients** – used with "Cancel signing". Select it to have Acrobat Sign tell the signers that the signing was cancelled.
